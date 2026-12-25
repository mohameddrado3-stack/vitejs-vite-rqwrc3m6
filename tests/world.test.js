import test from 'node:test';
import assert from 'node:assert/strict';
import {LEVELS,WORLD_BOUNDS} from '../src/game/levels/levels.js';
import {projectShadow,distance2D,isShadowOnSigil} from '../src/game/shadow/ShadowMath.js';
test('five ordered regions have unique identifiers',()=>{assert.equal(LEVELS.length,5);assert.equal(new Set(LEVELS.map(l=>l.id)).size,5);});
test('all starts, exits and sigils remain inside world bounds',()=>{for(const l of LEVELS)for(const p of [l.start,l.exit,...l.sigils]){assert.ok(p.x>WORLD_BOUNDS.minX&&p.x<WORLD_BOUNDS.maxX);assert.ok(p.z>WORLD_BOUNDS.minZ&&p.z<WORLD_BOUNDS.maxZ);}});
test('projected shadow follows cardinal light directions',()=>{const p={x:0,z:0};assert.ok(Math.abs(projectShadow(p,-Math.PI/2).z+4.1)<.0001);assert.ok(Math.abs(projectShadow(p,0).x-4.1)<.0001);assert.ok(Math.abs(projectShadow(p,Math.PI/2).z-4.1)<.0001);assert.ok(Math.abs(projectShadow(p,Math.PI).x+4.1)<.0001);});
test('sigil activation uses ground-plane distance',()=>{assert.equal(isShadowOnSigil({x:0,z:0},-Math.PI/2,{x:0,z:-4.1}),true);assert.equal(distance2D({x:0,z:0},{x:3,z:4}),5);});