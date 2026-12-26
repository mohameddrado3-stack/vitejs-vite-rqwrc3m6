import test from "node:test";
import assert from "node:assert/strict";

const radians = (degrees) => degrees * Math.PI / 180;

function rayIntersectsAabb(origin, direction, min, max, maxDistance = 48) {
  let entry = 0;
  let exit = maxDistance;

  for (let axis = 0; axis < 3; axis += 1) {
    const d = direction[axis];
    const o = origin[axis];

    if (Math.abs(d) < 1e-9) {
      if (o < min[axis] || o > max[axis]) return false;
      continue;
    }

    let near = (min[axis] - o) / d;
    let far = (max[axis] - o) / d;
    if (near > far) [near, far] = [far, near];

    entry = Math.max(entry, near);
    exit = Math.min(exit, far);
    if (entry > exit) return false;
  }

  return exit >= 0;
}

// Mirrors the first-region receiver geometry and 7x7 sample layout.
function measureCoverage(yawDegrees) {
  const pitch = radians(18);
  const yaw = radians(yawDegrees);
  const towardLight = [
    -Math.sin(yaw) * Math.cos(pitch),
    Math.sin(pitch),
    -Math.cos(yaw) * Math.cos(pitch)
  ];

  const halfWidth = 5.15 * 0.5 * 0.88;
  const halfHeight = 3.55 * 0.5 * 0.88;
  const boxes = [
    { min: [-1.425, 0.05, 8.79], max: [1.425, 5.05, 9.51] },
    { min: [-1.675, 4.99, 8.65], max: [1.675, 5.37, 9.65] }
  ];

  let hits = 0;
  const sampleCount = 49;

  for (let row = 0; row < 7; row += 1) {
    const y = 3.05 + ((row / 6) * 2 - 1) * halfHeight;
    for (let col = 0; col < 7; col += 1) {
      const x = ((col / 6) * 2 - 1) * halfWidth;
      const receiverPoint = [x, y, 11.96];
      const origin = receiverPoint.map((value, index) => value + towardLight[index] * 0.035);
      if (boxes.some((box) => rayIntersectsAabb(origin, towardLight, box.min, box.max))) {
        hits += 1;
      }
    }
  }

  return { hits, sampleCount, coverage: hits / sampleCount };
}

test("First Seal begins unsolved at 50 degrees", () => {
  const start = measureCoverage(50);
  assert.equal(start.sampleCount, 49);
  assert.ok(start.coverage < 0.28, `starting coverage ${start.coverage} must be below 28%`);
});

test("one Q rotation from 50 to 40 degrees charges the First Seal", () => {
  const solved = measureCoverage(40);
  assert.equal(solved.sampleCount, 49);
  assert.ok(solved.coverage >= 0.28, `target coverage ${solved.coverage} must reach 28%`);
});

test("one E rotation from the start does not solve the First Seal", () => {
  const wrongDirection = measureCoverage(60);
  assert.ok(wrongDirection.coverage < 0.28, `wrong-direction coverage ${wrongDirection.coverage} must remain below 28%`);
});

test("starting coverage sits between release and activation thresholds", () => {
  const start = measureCoverage(50);
  const solved = measureCoverage(40);
  assert.ok(start.coverage >= 0.12 && start.coverage < 0.28);
  assert.ok(solved.coverage > 0.28);
});
