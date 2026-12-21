const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');

const source = fs.readFileSync(path.join(__dirname, '../WebUI/app.js'), 'utf8');
function section(start, end) {
  const first = source.indexOf(start);
  const last = source.indexOf(end, first + start.length);
  assert.ok(first >= 0 && last > first, 'GameTime handler not found');
  return source.slice(first, last);
}
const gameTimeView = {
  mode: 'time', duration: '43200', sessions: [{ appId: 7 }],
  games: [], perGame: { 2: { mode: '86400' }, 3: { mode: 'target', target: '12.5' }, 4: { mode: '0' } }
};
const submitted = [];
const state = vm.createContext({
  gameTimeView, gameTimeLastSettings: new Map([[1, { mode: 'custom', minutes: 720 }], [7, { mode: '0' }]]),
  gameTimeRetrySettings: new Map([[3, { mode: 'target', target: '12.5' }]]),
  gameTimeGamesById: new Map([[1, {}], [3, {}], [7, {}]]),
  document: { documentElement: { lang: 'en' } },
  $() { return { value: '60' }; },
  toast() {},
  submitGameTimeBatch(games) { submitted.push(JSON.parse(JSON.stringify(games))); }
});

vm.runInContext(
  section('  function readGameTimeCommands(', '  function submitGameTimeBatch(') +
  section('  const eligibleGameTimeIds =', "  $('gametime-start').addEventListener") +
  section('  function retryGameTime(', "  $('gametime-results').addEventListener"),
  state);
const commands = JSON.parse(JSON.stringify(vm.runInContext('readGameTimeCommands([1, 2, 3, 4])', state)));
assert.deepEqual(commands, [
  { appId: 1, mode: 'duration', durationSeconds: 43200 },
  { appId: 2, mode: 'duration', durationSeconds: 86400 },
  { appId: 3, mode: 'target', targetHours: '12.5' },
  { appId: 4, mode: 'unlimited' }
]);
gameTimeView.perGame[2].mode = '1';
assert.equal(vm.runInContext('readGameTimeCommands([1, 2])', state), undefined);
vm.runInContext('retryGameTime([1, 3, 7, 404])', state);
assert.deepEqual(submitted, [[commands[0], commands[2]]]);
console.log('PASS GameTime WebUI validates presets and retries only eligible games with saved settings');
