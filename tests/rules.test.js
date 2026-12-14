import test from 'node:test';import assert from 'node:assert/strict';import {lines,result} from '../web/rules.js';
for(const mark of ['X','O'])for(const [index,line]of lines.entries())test(`${mark} wins line ${index+1}`,()=>{const board=Array(9).fill('');line.forEach(i=>board[i]=mark);assert.equal(result(board).winner,mark);assert.deepEqual(result(board).line,line)});
test('incomplete board is not a result',()=>assert.equal(result(['X','','','','O','','','','']),null));
test('full board without a line is a draw',()=>assert.equal(result(['X','O','X','X','O','O','O','X','X']).winner,'draw'));
