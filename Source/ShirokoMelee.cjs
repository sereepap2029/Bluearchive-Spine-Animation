const approvedHash = "shiroko-melee-review-v5";
const freeHandRegion = "review-far-fingers";
const guardEnd = 110;
const recoveryEnd = 182;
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

function prepareMelee(review) {
  const timeline = review.animations.HoldAndStrikeReview;
  if (review.skeleton.hash !== approvedHash || !timeline
      || !review.slots.some(({name}) => name === "review-sword")) {
    throw new Error("The approved Shiroko v5 melee review rig is required.");
  }

  // The approved prop is a preview only. The empty slot takes the equipped weapon in game.
  const prop = review.slots.find(({name}) => name === "review-sword");
  delete prop.attachment;
  const attachments = review.skins[0].attachments;
  delete attachments[prop.name];
  review.bones.push({name: "length", parent: prop.bone, x: 440});
  review.animations = {
    MeleeIdle: segment(timeline, 0, guardEnd),
    MeleeSwing: segment(timeline, guardEnd, recoveryEnd)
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

module.exports = {approvedHash, freeHandRegion, prepareMelee, rigidSatchel};
