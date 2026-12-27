const fs = require("node:fs/promises");
const path = require("node:path");

const root = path.resolve(__dirname, "..");
const work = path.join(root, "design/Shiroko/working");
const production = path.join(root, "design/Shiroko/build/Draft");
const destination = path.join(root, "1.7/Assets/Spine/Shiroko/Draft");

const exportsToPack = [
  ["combat-directional/south", "shiroko-south", "shiroko-combat-south-draft-v5"],
  ["combat-directional/north", "shiroko-north", "shiroko-combat-north-draft-v5"],
  ["combat-preview", "shiroko-combat", "shiroko-combat-east-draft-v6"]
];

async function promoteDraft() {
  const assets = await Promise.all(exportsToPack.map(async ([directory, stem, approvedHash]) => {
    const source = path.join(work, directory, stem);
    const [skeleton, atlas, texture] = await Promise.all([
      fs.readFile(`${source}.spine.json`, "utf8").then(JSON.parse),
      fs.readFile(`${source}.atlas`, "utf8"),
      fs.readFile(`${source}.png`)
    ]);
    const draft = skeleton.animations.DraftIdle;
    if (!draft || skeleton.skeleton.hash !== approvedHash) throw new Error(`Missing the approved DraftIdle export for ${stem}.`);

    skeleton.skins = skeleton.skins.filter(skin => skin.name !== "weapon-preview");
    skeleton.animations = {DraftIdle: draft};
    delete draft.slots["held-weapon"];
    delete draft.slots["preview-flare"];
    return {stem, skeleton, atlas, texture};
  }));

  await fs.mkdir(production, {recursive: true});
  await Promise.all(assets.flatMap(({stem, skeleton, atlas, texture}) => [
    fs.writeFile(path.join(production, `${stem}.spine.json`), JSON.stringify(skeleton) + "\n"),
    fs.writeFile(path.join(production, `${stem}.atlas.txt`), atlas),
    fs.writeFile(path.join(production, `${stem}.png`), texture)
  ]));
  console.log(`Saved approved draft rigs in ${production}`);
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
  console.log(`Packaged approved draft rigs in ${destination}`);
}

packDraft().catch(error => {
  console.error(error);
  process.exitCode = 1;
});
