const freeHandRegion = "review-far-fingers";
const guardEnd = 110;
const ticksPerSecond = 60;

const seconds = frames => Number((frames / ticksPerSecond).toFixed(6));

function segment(timeline, start, end) {
  const keyframes = Object.fromEntries(Object.entries(timeline.bones).map(([bone, tracks]) => [
    bone, Object.fromEntries(Object.entries(tracks).map(([name, keys]) => {
      if (!keys[end]) throw new Error(`Missing approved melee keys for ${bone}.${name}.`);
      const segment = keys.slice(start, end + 1).map((key, i) => ({...key, time: seconds(i)}));
      // Both clips loop or hand off at the approved guard pose.
      segment[0] = {...keys[0], time: 0};
      segment[segment.length - 1] = {...keys[0], time: seconds(end - start)};
      return [name, segment];
    }))
  ]));
  const begin = seconds(start);
  const finish = seconds(end);
  const slots = Object.fromEntries(Object.entries(timeline.slots).map(([slot, {attachment}]) => [
    slot, {attachment: [
      {time: 0, name: attachment.findLast(key => key.time <= begin)?.name ?? null},
      ...attachment.filter(key => key.time > begin && key.time < finish)
        .map(key => ({...key, time: Number((key.time - begin).toFixed(6))}))
    ]}
  ]));
  return {bones: keyframes, slots};
}

function prepareMelee(review, twoHanded = false) {
  const approvedHash = twoHanded ? "twohand-study-v2" : "shiroko-melee-review-v5";
  const clip = twoHanded ? "TwoHandedMelee" : "Melee";
  const timeline = review.animations.HoldAndStrikeReview;
  const prop = review.slots.find(({name}) => name === "review-sword");
  if (review.skeleton.hash !== approvedHash || !timeline || !prop) {
    throw new Error(`The approved ${approvedHash} review rig is required.`);
  }

  // The approved prop is a preview only. The empty slot takes the equipped weapon in game.
  delete prop.attachment;
  delete review.skins[0].attachments[prop.name];
  if (twoHanded) {
    const support = review.bones.find(bone => bone.name === "support-grip");
    if (support?.parent !== prop.bone || support.x !== -73 || (support.y ?? 0) !== 0) {
      throw new Error("The two-handed grip must match the approved hilt spacing.");
    }
  } else {
    review.bones.push({name: "length", parent: prop.bone, x: 440});
  }
  review.animations = {
    [clip + "Idle"]: segment(timeline, 0, guardEnd),
    [clip + "Swing"]: segment(timeline, guardEnd, twoHanded ? 216 : 182)
  };
  return review;
}

function rigidSatchel(melee) {
  const bag = melee.skins[0].attachments.satchel.satchel;
  const torso = melee.bones.findIndex(({name}) => name === "torso");
  const vertices = [];
  for (let i = 0; i < bag.vertices.length; i += 5) {
    const [influences, bone, x, y] = bag.vertices.slice(i, i + 5);
    if (influences !== 1 || bone !== torso) {
      throw new Error("The approved satchel must follow the torso as one piece.");
    }
    vertices.push(x, y);
  }
  return {...bag, vertices};
}

module.exports = {freeHandRegion, prepareMelee, rigidSatchel};
