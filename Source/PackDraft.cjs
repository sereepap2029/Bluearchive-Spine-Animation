const fs = require("node:fs/promises");
const path = require("node:path");

const root = path.resolve(__dirname, "..");
const work = path.join(root, "design/Shiroko/working");
const production = path.join(root, "design/Shiroko/build/Draft");
const destination = path.join(root, "1.7/Assets/Spine/Shiroko/Draft");
const approvedAim = path.join(work, "aim-shoot/v4");

const exportsToPack = [
  ["south", "shiroko-south", "combat-directional/south"],
  ["north", "shiroko-north", "combat-directional/north"],
  ["east", "shiroko-combat", "combat-preview"]
];

const hideSlots = slots => Object.fromEntries(slots.map(({name}) => [name, {attachment: [{name: null}]}]));
const setupSlots = slots => Object.fromEntries(slots.filter(slot => slot.attachment)
  .map(({name, attachment}) => [name, {attachment: [{name: attachment}]}]));
const withoutSetup = slots => slots.map(({attachment, ...slot}) => slot);

function graftLayer(skeleton, layer, prefix, regionPath) {
  const boneOffset = skeleton.bones.length;
  skeleton.bones.push(...layer.bones.map(bone => ({
    ...bone, name: prefix(bone.name), parent: bone.parent ? prefix(bone.parent) : "root"
  })));

  const defaultSkin = skeleton.skins[0].attachments;
  for (const [slot, attachments] of Object.entries(layer.skins[0].attachments)) {
    defaultSkin[prefix(slot)] = Object.fromEntries(Object.entries(attachments).map(([name, attachment]) => {
      const vertices = attachment.vertices.slice();
      if (vertices.length !== attachment.uvs.length) {
        for (let offset = 0; offset < vertices.length;) {
          const influences = vertices[offset++];
          for (let i = 0; i < influences; i++, offset += 4) vertices[offset] += boneOffset;
        }
      }
      return [name, {...attachment, path: regionPath(attachment.path ?? name), vertices}];
    }));
  }

  return layer.slots.map(slot => ({...slot, name: prefix(slot.name), bone: prefix(slot.bone)}));
}

function renameClip(clip, prefix) {
  const renameTracks = tracks => Object.fromEntries(Object.entries(tracks ?? {}).map(([name, track]) => [prefix(name), track]));
  return {
    bones: renameTracks(clip.bones),
    slots: renameTracks(clip.slots),
    ...(clip.drawOrder && {drawOrder: clip.drawOrder.map(key => key.offsets
      ? {...key, offsets: key.offsets.map(offset => ({...offset, slot: prefix(offset.slot)}))}
      : key)})
  };
}

function combineSouth(front, side) {
  const skeleton = structuredClone(side.skeleton);
  const prefix = name => `front-carry-${name}`;
  const sideSlots = skeleton.slots;
  const frontSlots = graftLayer(skeleton, front.skeleton, prefix, prefix);
  skeleton.slots = [...frontSlots, ...withoutSetup(sideSlots)];
  for (const name of ["DraftIdle", "DraftWalk"]) {
    const carry = renameClip(front.skeleton.animations[name], prefix);
    carry.slots = {...hideSlots(sideSlots), ...carry.slots};
    skeleton.animations[name] = carry;
  }
  for (const name of ["Aim", "Shoot"]) {
    const clip = skeleton.animations[name];
    clip.slots = {...setupSlots(sideSlots), ...clip.slots, ...hideSlots(frontSlots)};
  }

  // The combined atlas reuses both existing texture pages.
  const frontPage = front.atlas.trim().split(/\r?\n/).map((line, index) =>
    index > 0 && line && !line.includes(":") ? prefix(line) : line).join("\n");
  skeleton.skeleton.hash = "shiroko-south-combined-combat-v1";
  return {...front, skeleton, atlas: `${side.atlas.trimEnd()}\n\n${frontPage}\n`};
}

function addUniformPoses(asset, regular) {
  const {skeleton} = asset;
  const prefix = name => `regular-${name}`;
  const combatSlots = skeleton.slots;
  // The side combat page contains the original idle regions at the same coordinates.
  const regularSlots = graftLayer(skeleton, regular, prefix, name => name);
  skeleton.slots = [...regularSlots, ...withoutSetup(combatSlots)];

  for (const name of ["DraftIdle", "DraftWalk", "Aim", "Shoot"]) {
    const clip = skeleton.animations[name];
    clip.slots = {...setupSlots(combatSlots), ...clip.slots, ...hideSlots(regularSlots)};
  }
  for (const name of ["Idle", "Walk"]) {
    const clip = renameClip(regular.animations[name], prefix);
    clip.slots = {...hideSlots(combatSlots), ...setupSlots(regularSlots), ...clip.slots};
    skeleton.animations[name] = clip;
  }

  skeleton.skeleton.hash = `${skeleton.skeleton.hash}-uniform-v1`;
}

function shareRegularPage(sideAtlas, regularAtlas) {
  const regions = [...regularAtlas.matchAll(/^([^:\r\n]+)\r?\nbounds: ([^\r\n]+)$/gm)];
  const sideRegions = new Map([...sideAtlas.matchAll(/^([^:\r\n]+)\r?\nbounds: ([^\r\n]+)$/gm)]
    .map(([, name, bounds]) => [name, bounds]));
  if (!regions.length || regions.some(([, name, bounds]) => sideRegions.get(name) !== bounds)) {
    throw new Error("The approved idle atlas regions must match the side combat page.");
  }

  return regularAtlas.trim().replace(/^[^\r\n]+/, sideAtlas.split(/\r?\n/, 1)[0]);
}

async function promoteDraft() {
  const assets = await Promise.all(exportsToPack.map(async ([facing, stem, directory]) => {
    const source = path.join(work, directory, stem);
    const hasAim = facing !== "south";
    const rigFolder = path.join(hasAim ? approvedAim : path.join(work, "draft-walk"), facing);
    const candidate = path.join(rigFolder, `${stem}.spine.json`);
    const [skeleton, atlas, texture] = await Promise.all([
      fs.readFile(candidate, "utf8").then(JSON.parse),
      fs.readFile(`${source}.atlas`, "utf8"),
      fs.readFile(`${source}.png`)
    ]);
    const expectedHash = hasAim ? `shiroko-${facing}-aim-shoot-preview-v4` : "shiroko-south-draft-walk-v1-ear-flick-v1";
    const {DraftIdle, DraftWalk, Aim, Shoot, AimPitch} = skeleton.animations;
    if (!DraftIdle || !DraftWalk || skeleton.skeleton.hash !== expectedHash
        || (hasAim && (!Aim || !Shoot || !AimPitch))) {
      throw new Error(`Missing the approved animation export for ${stem}.`);
    }

    if (facing === "east") {
      const guides = await fs.readFile(path.join(rigFolder, "weapon-guides.json"), "utf8").then(JSON.parse);
      for (const [side, arm] of Object.entries(guides.armGuides)) {
        const mount = side === "near" ? "weapon-grip" : "weapon-support";
        const grip = side === "near" ? guides.weaponGrip : guides.weaponSupport;
        skeleton.bones.push(
          {name: `aim-hand-wrist-${side}`, parent: mount, x: arm.wrist[0] - grip[0], y: grip[1] - arm.wrist[1]},
          {name: `aim-sleeve-wrist-${side}`, parent: `aim-forearm-${side}`,
            x: arm.wrist[0] - arm.elbow[0], y: arm.elbow[1] - arm.wrist[1]}
        );
      }
    }

    skeleton.skins = skeleton.skins.filter(skin => skin.name !== "weapon-preview");
    skeleton.animations = hasAim ? {DraftIdle, DraftWalk, Aim, Shoot, AimPitch} : {DraftIdle, DraftWalk};
    for (const clip of hasAim ? [DraftIdle, DraftWalk, Aim, Shoot] : [DraftIdle, DraftWalk]) {
      delete clip.slots["held-weapon"];
      delete clip.slots["preview-flare"];
    }
    return {stem, skeleton, atlas, texture};
  }));

  const south = assets.findIndex(asset => asset.stem === "shiroko-south");
  const side = assets.find(asset => asset.stem === "shiroko-combat");
  assets[south] = combineSouth(assets[south], side);
  const regularPath = path.join(production, "../shiroko");
  const [regular, regularAtlas] = await Promise.all([
    fs.readFile(`${regularPath}.spine.json`, "utf8").then(JSON.parse),
    fs.readFile(`${regularPath}.atlas.txt`, "utf8")
  ]);
  const regularPage = shareRegularPage(side.atlas, regularAtlas);
  const north = assets.find(asset => asset.stem === "shiroko-north");
  north.atlas = `${north.atlas.trimEnd()}\n\n${regularPage}\n`;
  for (const asset of assets) addUniformPoses(asset, regular);

  await fs.mkdir(production, {recursive: true});
  await Promise.all(assets.flatMap(({stem, skeleton, atlas, texture}) => [
    fs.writeFile(path.join(production, `${stem}.spine.json`), JSON.stringify(skeleton) + "\n"),
    fs.writeFile(path.join(production, `${stem}.atlas.txt`), atlas),
    fs.writeFile(path.join(production, `${stem}.png`), texture)
  ]));
  console.log(`Saved approved uniform rigs in ${production}`);
}

async function packDraft() {
  if (process.argv.includes("--promote")) {
    await promoteDraft();
    return;
  }

  const files = exportsToPack.flatMap(([, stem]) => [".spine.json", ".atlas.txt", ".png"].map(ext => stem + ext));
  await Promise.all(files.map(file => fs.access(path.join(production, file))));
  await fs.mkdir(destination, {recursive: true});
  await Promise.all(files.map(file => fs.copyFile(path.join(production, file), path.join(destination, file))));
  console.log(`Packaged approved uniform rigs in ${destination}`);
}

packDraft().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
