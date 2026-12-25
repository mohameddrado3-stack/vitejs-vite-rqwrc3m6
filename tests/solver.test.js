import test from 'node:test';
import assert from 'node:assert/strict';
import { LEVELS } from '../src/game/data/levels.js';
import { SHADOW_OFFSETS } from '../src/game/config.js';
import { solveLevel, validateLevels } from '../src/game/logic/solver.js';
test('all ten chambers are solvable after activating every sigil',()=>{const results=validateLevels(LEVELS,SHADOW_OFFSETS);assert.equal(results.length,10);assert.ok(results.every(x=>x.solvable),JSON.stringify(results));assert.ok(results.every(x=>x.minMoves>0))});
test('chapter two includes mirrors and lenses',()=>{assert.ok(LEVELS.slice(5).some(x=>(x.mirrors||[]).length));assert.ok(LEVELS.slice(5).some(x=>(x.lenses||[]).length));assert.equal(solveLevel(LEVELS[9],SHADOW_OFFSETS).solvable,true)});
