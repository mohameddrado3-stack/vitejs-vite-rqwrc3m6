export function projectShadow(position, angle, reach = 4.1) {
  return { x: position.x + Math.cos(angle) * reach, z: position.z + Math.sin(angle) * reach };
}
export function distance2D(a, b) {
  return Math.hypot(a.x - b.x, a.z - b.z);
}
export function isShadowOnSigil(position, angle, sigil, reach = 4.1, radius = 1.05) {
  return distance2D(projectShadow(position, angle, reach), sigil) <= radius;
}