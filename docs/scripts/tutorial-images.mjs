// Generates the images of the Tutorial in src/assets/tutorial: diagrams, and screenshots of the terminal that show the
// output of the tutorial's sample build in samples/tutorial.
// Run it with `node scripts/tutorial-images.mjs` from the docs folder after changing the sample or the output of baun.
// Pass the names of images to make only those, such as `node scripts/tutorial-images.mjs help skip`.
//
// The screenshots run the sample through scripts/capture, which gives the build a console that writes colors. Times,
// paths and the version are replaced with fixed ones, so the images only change when the output does. The colors
// come from Starlight's variables, so the images follow the light and dark theme.
//
// plan.png is a screenshot of the page `baun Pack --plan` opens, taken with Chrome or Edge without a window. Set
// CHROME to the path of the browser if it isn't installed in the usual place.

import { execFileSync, spawnSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const docs = join(dirname(fileURLToPath(import.meta.url)), '..');
const repository = join(docs, '..');
const sample = join(repository, 'samples', 'tutorial');
const output = join(docs, 'src', 'assets', 'tutorial');
const only = process.argv.slice(2);

const escape = text => text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
const round = value => Math.round(value * 100) / 100;

// Terminal screenshots ---------------------------------------------------------------------------------------------

/**
 * A screenshot: `command` is shown after the prompt, `args` are passed to the build and `env` is added to its
 * environment. `cli` runs the baun tool in an empty folder instead of the sample. `from` leaves out the lines before
 * the first one that contains its text. `logging` adds calls to the logging configuration of the sample while it runs.
 */
const screenshots = [
	{ name: 'init', command: 'baun init --project', cli: true, args: ['init', '--project'] },
	{ name: 'first-run', command: 'baun', args: [] },
	{ name: 'help', command: 'baun --help', args: ['--help'] },
	{ name: 'skip', command: 'baun Pack --skip Test', args: ['Pack', '--skip', 'Test'] },
	{ name: 'condition', command: 'baun Push', args: ['Push'], from: 'Skipping' },
	{ name: 'required', command: 'baun --solution ""', args: ['--solution', ''] },
	{ name: 'requires', command: 'CI=true baun Push', args: ['Push'], env: { CI: 'true' }, from: 'dotnet pack' },
	{ name: 'greet', command: 'baun Greet --names Ada --names Grace --skip', args: ['Greet', '--names', 'Ada', '--names', 'Grace', '--skip'] },
	{ name: 'zip', command: 'baun Zip --skip Restore', args: ['Zip', '--skip', 'Restore'] },
	{ name: 'errors', command: 'baun Changelog.Validate --changelog.file NOTES.md', args: ['Changelog.Validate', '--changelog.file', 'NOTES.md'] },
	{ name: 'header-underline', command: 'baun Restore', args: ['Restore'], logging: '.StepHeader(StepHeaders.Underline)' },
	{ name: 'header-line', command: 'baun Restore', args: ['Restore'], logging: '.StepHeader(StepHeaders.Line)' },
	{
		name: 'custom-output',
		command: 'baun Restore',
		args: ['Restore'],
		logging: '.OutputTemplate("[{Level:u3}] {Message}")\n            .Summary(_ => { })\n            .ResultLine(result => result.Out.WriteLine(result.Succeeded ? "OK" : "FAILED"))',
	},
	{ name: 'verbosity', command: 'baun SetVersion --verbosity warning', args: ['SetVersion', '--verbosity', 'warning'] },
];

// The colors of baun's theme (src/Shared/Theme.cs) as ANSI codes, and the classes that draw them.
const colors = new Map([
	['38;5;8', 'faint'],
	['38;2;107;129;255', 'accent'],
	['38;5;2', 'green'],
	['38;5;10', 'green'],
	['38;5;1', 'red'],
	['38;5;9', 'red'],
	['38;5;3', 'yellow'],
	['38;5;11', 'yellow'],
]);

function build(project) {
	execFileSync('dotnet', ['build', project, '--verbosity', 'quiet', '-nologo'], { stdio: 'inherit' });
}

function capture(screenshot, cliFolder) {
	const assembly = screenshot.cli
		? join(repository, 'src', 'Baun.Cli', 'bin', 'Debug', 'net10.0', 'Baun.Cli.dll')
		: join(sample, 'build', 'bin', 'Debug', 'net10.0', '_build.dll');
	const environment = { ...process.env, CAPTURE_BUILD: assembly, CAPTURE_WIDTH: String(columns), ...screenshot.env };

	for (const variable of ['CI', 'GITHUB_ACTIONS', 'TF_BUILD', 'GITLAB_CI', 'TEAMCITY_VERSION', 'BAUN_VERBOSITY']) {
		if (!screenshot.env?.[variable]) delete environment[variable];
	}

	const result = spawnSync('dotnet', [join(docs, 'scripts', 'capture', 'bin', 'Debug', 'net10.0', 'Capture.dll'), ...screenshot.args], {
		cwd: screenshot.cli ? cliFolder : sample,
		env: environment,
		encoding: 'utf8',
	});

	return normalize(result.stdout + result.stderr, screenshot.cli ? cliFolder : sample);
}

// Replaces what changes from run to run: times, durations, the folder and the version of the repository's tag.
function normalize(text, folder) {
	const version = spawnSync('git', ['tag', '--points-at', 'HEAD', '--sort=-version:refname'], { cwd: repository, encoding: 'utf8' })
		.stdout.split('\n')[0].trim().replace(/^v/, '');

	let first;
	text = text
		.replace(/\r/g, '')
		.replace(/\x1b\][^\x07\x1b]*(\x07|\x1b\\)/g, '')
		.replace(/(?<!\d)(\d\d):(\d\d):(\d\d)(?!\d)/g, (_, h, m, s) => {
			const seconds = +h * 3600 + +m * 60 + +s;
			first ??= seconds;
			const time = 14 * 3600 + 3 * 60 + 52 + seconds - first;
			return [time / 3600, (time / 60) % 60, time % 60].map(part => String(Math.floor(part)).padStart(2, '0')).join(':');
		})
		// Durations of the summary and the result line, keeping their length so the table stays aligned.
		.replace(/(?<!< )(?<![\d.])\d+s(?=(\x1b\[[\d;]*m| )*$)/gm, duration => (duration.length === 2 ? '2s' : '1'.padEnd(duration.length - 1, '3') + 's'))
		.replace(/(Build (?:succeeded in|failed after) )\d+s/g, (_, start) => `${start}6s`);

	const folders = [folder, folder.replace(/\\/g, '/')];
	for (const path of folders) {
		text = text.split(path).join('~/greeter');
	}

	// Paths with forward slashes, as on Linux and macOS.
	text = text.replace(/(?<=[\w.~])\\(?=[\w.])/g, '/');

	if (version) {
		text = text.split(version).join('1.1.0');
	}

	return text;
}

// Wraps a line of runs at the column limit. The lines after the first start below the message of a log line.
function wrap(runs) {
	const chars = runs.flatMap(run => [...run.text].map(char => ({ char, color: run.color })));
	if (chars.length <= columns) return [runs];

	const plain = chars.map(item => item.char).join('');
	const indent = /^\d\d:\d\d:\d\d \w{3} /.test(plain) ? 13 : 4;
	const rows = [];
	let rest = chars;
	let first = true;

	while (rest.length > 0) {
		const room = first ? columns : columns - indent;
		let cut = rest.length;

		if (rest.length > room) {
			cut = room;
			while (cut > room / 2 && rest[cut].char !== ' ') cut--;
			if (rest[cut].char !== ' ') cut = room;
		}

		const row = rest.slice(0, cut);
		rest = rest.slice(cut).slice(rest[cut]?.char === ' ' ? 1 : 0);
		rows.push([...(first ? [] : [{ text: ' '.repeat(indent), color: null }]), ...joinRuns(row)]);
		first = false;
	}

	return rows;
}

function joinRuns(chars) {
	const runs = [];
	for (const { char, color } of chars) {
		if (runs.length && runs.at(-1).color === color) runs.at(-1).text += char;
		else runs.push({ text: char, color });
	}
	return runs;
}

// Splits a line into runs of text with the same color.
function parse(line) {
	const runs = [];
	let color = null;
	let index = 0;

	for (const match of line.matchAll(/\x1b\[([\d;]*)m/g)) {
		if (match.index > index) runs.push({ text: line.slice(index, match.index), color });
		const code = match[1];
		color = code === '0' || code === '' || code === '39' ? null : colors.get(code) ?? color;
		index = match.index + match[0].length;
	}

	if (index < line.length) runs.push({ text: line.slice(index), color });
	return runs;
}

// Lines longer than this wrap, so the text stays readable when the image fits the page.
const columns = 80;
const charWidth = 7.83;
const lineHeight = 19;
const padding = 16;
const barHeight = 30;

function terminal(screenshot, text) {
	const id = `tt-${screenshot.name}`;
	let lines = text.replace(/\n+$/, '').split('\n');

	// Drops the empty line most output starts with, since the prompt is above it.
	while (lines.length && parse(lines[0]).every(run => !run.text.trim())) lines.shift();

	if (screenshot.from) {
		lines = ['\x1b[38;5;8m…\x1b[0m', ...lines.slice(lines.findIndex(line => line.includes(screenshot.from)))];
	}

	const rows = [[{ text: '$ ', color: 'accent' }, { text: screenshot.command, color: null }], [], ...lines.flatMap(line => wrap(parse(line)))];
	const columns = Math.max(...rows.map(row => row.reduce((length, run) => length + [...run.text].length, 0)));
	const width = Math.ceil(Math.max(columns * charWidth + padding * 2, 360));
	const height = barHeight + padding + rows.length * lineHeight + padding - 4;

	const texts = rows.map((row, index) => {
		const y = barHeight + padding + index * lineHeight + 13;
		let column = 0;
		const spans = [];

		for (const run of row) {
			const length = [...run.text].length;
			if (run.text.trim()) {
				const x = round(padding + column * charWidth);
				const textLength = round(length * charWidth);
				spans.push(`<text x="${x}" y="${y}" textLength="${textLength}" lengthAdjust="spacingAndGlyphs"${run.color ? ` class="tt-${run.color}"` : ''}>${escape(run.text)}</text>`);
			}
			column += length;
		}

		return spans.join('');
	}).filter(Boolean);

	const s = `#${id}`;
	const style = [
		`${s}{font-family:var(--__sl-font-mono);font-size:13px;--tt-green:var(--sl-color-green);--tt-red:var(--sl-color-red);--tt-yellow:var(--sl-color-orange)}`,
		`:root[data-theme='light'] ${s}{--tt-green:hsl(140,70%,28%);--tt-red:hsl(var(--sl-hue-red),85%,45%);--tt-yellow:hsl(35,95%,35%)}`,
		`${s} .tt-window{fill:var(--sl-color-gray-6);stroke:var(--sl-color-gray-5)}`,
		`${s} .tt-bar{fill:var(--sl-color-gray-5)}`,
		`${s} .tt-dot{fill:var(--sl-color-gray-4)}`,
		`${s} text{fill:var(--sl-color-white);white-space:pre}`,
		`${s} .tt-faint{fill:var(--sl-color-gray-3)}`,
		`${s} .tt-accent{fill:#6b81ff}`,
		`${s} .tt-green{fill:var(--tt-green)}`,
		`${s} .tt-red{fill:var(--tt-red)}`,
		`${s} .tt-yellow{fill:var(--tt-yellow)}`,
	];

	const plain = rows.map(row => row.map(run => run.text).join('')).join('\n');

	return [
		`<svg id="${id}" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${width} ${height}" width="${width}" height="${height}" role="img" aria-label="Terminal: ${escape(screenshot.command)}">`,
		`<title>${escape(plain)}</title>`,
		`<style>${style.join('')}</style>`,
		`<rect class="tt-window" x="0.5" y="0.5" width="${width - 1}" height="${height - 1}" rx="8"/>`,
		`<path class="tt-bar" d="M8.5,0.5 H${width - 8.5} A8,8 0 0 1 ${width - 0.5},8.5 V${barHeight} H0.5 V8.5 A8,8 0 0 1 8.5,0.5 Z"/>`,
		...[0, 1, 2].map(index => `<circle class="tt-dot" cx="${18 + index * 18}" cy="${barHeight / 2}" r="5"/>`),
		...texts,
		`</svg>`,
		'',
	].join('\n');
}

// Diagrams ---------------------------------------------------------------------------------------------------------

/**
 * A diagram of boxes and arrows. A box has a position, a size and lines of text: the first is its title, the others
 * are smaller. `kind` is `accent` for a box to highlight, `faint` for one in the background, or `code` for a box of
 * code. An edge goes from the right of one box to the left of another, or `down` from the bottom to the top. `dashed`
 * and `dotted` change its line, and `label` is written next to it.
 */
const diagrams = [
	{
		name: 'overview',
		title: 'You write steps in Build.cs, baun works out which ones to run and in which order, runs them and writes a summary',
		boxes: [
			{ id: 'build', x: 0, y: 0, w: 150, h: 64, lines: ['Build.cs', 'your steps in C#'], kind: 'code' },
			{ id: 'baun', x: 200, y: 0, w: 150, h: 64, lines: ['baun Test', 'picks steps and order'], kind: 'accent' },
			{ id: 'run', x: 400, y: 0, w: 150, h: 64, lines: ['Run', 'one step at a time'] },
			{ id: 'summary', x: 600, y: 0, w: 150, h: 64, lines: ['Summary', '✓ Build succeeded'] },
		],
		edges: [
			{ from: 'build', to: 'baun' },
			{ from: 'baun', to: 'run' },
			{ from: 'run', to: 'summary' },
		],
	},
	{
		name: 'steps',
		title: 'The steps of the sample: Compile depends on Restore and SetVersion, Test and Pack depend on Compile, and Clean runs before Restore',
		boxes: [
			{ id: 'Clean', x: 0, y: 0, w: 110, h: 40, lines: ['Clean'], kind: 'faint' },
			{ id: 'Restore', x: 170, y: 0, w: 110, h: 40, lines: ['Restore'] },
			{ id: 'SetVersion', x: 170, y: 70, w: 110, h: 40, lines: ['SetVersion'] },
			{ id: 'Compile', x: 340, y: 35, w: 110, h: 40, lines: ['Compile'] },
			{ id: 'Test', x: 510, y: 0, w: 110, h: 40, lines: ['Test'], kind: 'accent', tag: 'entry step' },
			{ id: 'Pack', x: 680, y: 35, w: 110, h: 40, lines: ['Pack'] },
		],
		edges: [
			{ from: 'Clean', to: 'Restore', dashed: true },
			{ from: 'Restore', to: 'Compile' },
			{ from: 'SetVersion', to: 'Compile' },
			{ from: 'Compile', to: 'Test' },
			{ from: 'Compile', to: 'Pack' },
			{ from: 'Test', to: 'Pack' },
		],
		legend: true,
	},
	{
		name: 'parameter-sources',
		title: 'baun reads a parameter from the command line, then environment variables, then .baun/parameters.json, and the first one with a value wins',
		boxes: [
			{ id: 'cli', x: 0, y: 0, w: 260, h: 48, lines: ['1. Command line', '--configuration Debug'] },
			{ id: 'env', x: 0, y: 64, w: 260, h: 48, lines: ['2. Environment variable', 'CONFIGURATION=Debug'] },
			{ id: 'json', x: 0, y: 128, w: 260, h: 48, lines: ['3. .baun/parameters.json', '"Configuration": "Debug"'] },
			{ id: 'initial', x: 0, y: 192, w: 260, h: 48, lines: ['4. Initial value', '= Configuration.Release'], kind: 'faint' },
			{ id: 'parameter', x: 360, y: 88, w: 220, h: 64, lines: ['Configuration', 'first one with a value wins'], kind: 'accent' },
		],
		edges: [
			{ from: 'cli', to: 'parameter' },
			{ from: 'env', to: 'parameter' },
			{ from: 'json', to: 'parameter' },
			{ from: 'initial', to: 'parameter', dashed: true },
		],
	},
	{
		name: 'tools',
		title: 'A tool call builds settings, runs the tool, writes its output to the log and returns a result, or fails the step',
		boxes: [
			{ id: 'settings', x: 0, y: 30, w: 210, h: 64, lines: ['DotNet.Build(s => s…)', 'settings'], kind: 'code' },
			{ id: 'process', x: 260, y: 30, w: 170, h: 64, lines: ['dotnet build …', 'runs the tool'], kind: 'accent' },
			{ id: 'log', x: 480, y: 0, w: 190, h: 52, lines: ['Log', 'each line of output'] },
			{ id: 'result', x: 480, y: 72, w: 190, h: 52, lines: ['ToolResult', 'exit code 0'] },
			{ id: 'fail', x: 720, y: 72, w: 170, h: 52, lines: ['Step fails', 'any other exit code'], kind: 'faint' },
		],
		edges: [
			{ from: 'settings', to: 'process' },
			{ from: 'process', to: 'log' },
			{ from: 'process', to: 'result' },
			{ from: 'result', to: 'fail', dashed: true },
		],
	},
	{
		name: 'lifecycle',
		title: 'The order of a run, with the hooks that run at each point',
		rows: [
			['Configure the build', 'IConfigureBuild'],
			['Start', 'IOnBuildCreated'],
			['Read parameters and check requirements', 'IOnBuildInitialized'],
			['Run each step', 'IOnStepStarted, IOnStepSucceeded or IOnStepFailed, IOnStepCompleted'],
			['End', 'IOnBuildSucceeded or IOnBuildFailed, IOnBuildCompleted'],
			['Write the summary', ''],
		],
	},
	{
		name: 'modules',
		title: 'The ChangelogSteps module has its own steps and parameters, and two builds plug it in with [Uses<ChangelogSteps>]',
		boxes: [
			{ id: 'module', x: 260, y: 0, w: 260, h: 84, lines: ['ChangelogSteps', 'Changelog.Validate', 'Changelog.Format', '--changelog.file'], kind: 'accent' },
			{ id: 'greeter', x: 0, y: 150, w: 260, h: 52, lines: ['Greeter build', '[Uses<ChangelogSteps>]'], kind: 'code' },
			{ id: 'other', x: 520, y: 150, w: 260, h: 52, lines: ['Another build', '[Uses<ChangelogSteps>]'], kind: 'code' },
		],
		edges: [
			{ from: 'module', to: 'greeter', down: true },
			{ from: 'module', to: 'other', down: true },
		],
	},
	{
		name: 'ci',
		title: 'The same build runs on your machine and on a CI server, and only the parts that check for CI act differently',
		boxes: [
			{ id: 'build', x: 0, y: 60, w: 170, h: 64, lines: ['Build.cs', 'one build'], kind: 'code' },
			{ id: 'local', x: 250, y: 0, w: 300, h: 76, lines: ['Your machine: baun Pack', 'a heading for each step', 'IsLocalBuild is true'] },
			{ id: 'ci', x: 250, y: 108, w: 300, h: 76, lines: ['CI server: ./build.sh Pack', 'a log group for each step', 'IsCIBuild is true'], kind: 'accent' },
		],
		edges: [
			{ from: 'build', to: 'local' },
			{ from: 'build', to: 'ci' },
		],
	},
];

function textBlock(x, y, lines, kind) {
	return lines.map((line, index) => {
		const cls = index === 0 ? `td-title${kind === 'code' ? ' td-mono' : ''}` : 'td-sub';
		return `<text class="${cls}" x="${x}" y="${y + index * 18}">${escape(line)}</text>`;
	}).join('');
}

function renderBoxes(diagram, id) {
	const pad = 8;
	const top = diagram.boxes.some(box => box.tag) ? 22 : 0;
	const boxes = new Map(diagram.boxes.map(box => [box.id, { ...box, x: box.x + pad, y: box.y + pad + top }]));
	const width = Math.max(...[...boxes.values()].map(box => box.x + box.w)) + pad;
	let height = Math.max(...[...boxes.values()].map(box => box.y + box.h)) + pad;
	const parts = [];

	for (const edge of diagram.edges) {
		const from = boxes.get(edge.from);
		const to = boxes.get(edge.to);
		let d;

		if (edge.down) {
			const x1 = from.x + from.w / 2, y1 = from.y + from.h;
			const x2 = to.x + to.w / 2, y2 = to.y - 3;
			const bend = (y2 - y1) / 2;
			d = `M${x1},${y1} C${x1},${y1 + bend} ${x2},${y2 - bend} ${x2},${y2}`;
		} else {
			const x1 = from.x + from.w, y1 = from.y + from.h / 2;
			const x2 = to.x - 3, y2 = to.y + to.h / 2;
			const bend = Math.max(20, (x2 - x1) / 2);
			d = y1 === y2 ? `M${x1},${y1} L${x2},${y2}` : `M${x1},${y1} C${x1 + bend},${y1} ${x2 - bend},${y2} ${x2},${y2}`;
		}

		parts.push(`<path class="td-edge${edge.dashed ? ' td-dashed' : ''}" d="${d}" marker-end="url(#${id}-arrow)"/>`);
	}

	for (const box of boxes.values()) {
		const kind = box.kind ?? 'plain';
		parts.push(`<rect class="td-box td-${kind}" x="${box.x}" y="${box.y}" width="${box.w}" height="${box.h}" rx="8"/>`);
		const textHeight = 15 + (box.lines.length - 1) * 18;
		parts.push(textBlock(box.x + 14, round(box.y + (box.h - textHeight) / 2 + 12), box.lines, kind));
		if (box.tag) parts.push(`<text class="td-tag" x="${box.x + 2}" y="${box.y - 8}">${escape(box.tag)}</text>`);
	}

	if (diagram.legend) {
		const y = height + 16;
		parts.push(`<path class="td-edge" d="M${pad},${y} L${pad + 36},${y}" marker-end="url(#${id}-arrow)"/>`);
		parts.push(`<text class="td-sub" x="${pad + 46}" y="${y + 4}">DependsOn</text>`);
		parts.push(`<path class="td-edge td-dashed" d="M${pad + 150},${y} L${pad + 186},${y}" marker-end="url(#${id}-arrow)"/>`);
		parts.push(`<text class="td-sub" x="${pad + 196}" y="${y + 4}">Before or After (order only)</text>`);
		height = y + 14;
	}

	return { width, height, parts };
}

function renderRows(diagram) {
	const pad = 8;
	const boxWidth = 300;
	const rowHeight = 44;
	const gap = 18;
	const parts = [];
	let width = 0;

	diagram.rows.forEach(([stage, hook], index) => {
		const y = pad + index * (rowHeight + gap);
		parts.push(`<rect class="td-box${index === 3 ? ' td-accent' : ''}" x="${pad}" y="${y}" width="${boxWidth}" height="${rowHeight}" rx="8"/>`);
		parts.push(`<text class="td-title" x="${pad + 14}" y="${y + 27}">${escape(stage)}</text>`);

		if (index < diagram.rows.length - 1) {
			const x = pad + boxWidth / 2;
			parts.push(`<path class="td-edge" d="M${x},${y + rowHeight} L${x},${y + rowHeight + gap - 3}" marker-end="url(#td-${diagram.name}-arrow)"/>`);
		}

		if (hook) {
			const hx = pad + boxWidth + 24;
			parts.push(`<path class="td-edge td-dotted" d="M${pad + boxWidth},${y + rowHeight / 2} L${hx - 6},${y + rowHeight / 2}"/>`);
			parts.push(`<text class="td-hook" x="${hx}" y="${y + rowHeight / 2 + 5}">${escape(hook)}</text>`);
			width = Math.max(width, hx + hook.length * 7.83 + pad);
		}
	});

	return { width: Math.ceil(width), height: pad * 2 + diagram.rows.length * (rowHeight + gap) - gap, parts };
}

function diagram(diagram) {
	const id = `td-${diagram.name}`;
	const { width, height, parts } = diagram.rows ? renderRows(diagram) : renderBoxes(diagram, id);
	const s = `#${id}`;
	const style = [
		`${s}{font-family:var(--__sl-font);font-size:14px;overflow:visible}`,
		`${s} .td-box{fill:var(--sl-color-gray-6);stroke:var(--sl-color-gray-5);stroke-width:1}`,
		`${s} .td-accent{fill:var(--sl-color-accent-low);stroke:var(--sl-color-accent);stroke-width:1.5}`,
		`${s} .td-faint{fill:none;stroke:var(--sl-color-gray-4);stroke-dasharray:4 4}`,
		`${s} .td-code{stroke:var(--sl-color-gray-4)}`,
		`${s} .td-title{fill:var(--sl-color-white);font-weight:600}`,
		`${s} .td-mono{font-family:var(--__sl-font-mono);font-size:13px}`,
		`${s} .td-sub{fill:var(--sl-color-gray-2);font-size:12.5px}`,
		`${s} .td-tag{fill:var(--sl-color-accent);font-size:12px}`,
		`${s} .td-hook{fill:var(--sl-color-accent);font-family:var(--__sl-font-mono);font-size:12.5px}`,
		`${s} .td-edge{fill:none;stroke:var(--sl-color-gray-3);stroke-width:1.5}`,
		`${s} .td-dashed{stroke-dasharray:6 4}`,
		`${s} .td-dotted{stroke-dasharray:1 4;stroke-linecap:round}`,
		`${s} .td-arrow{fill:var(--sl-color-gray-3)}`,
	];

	return [
		`<svg id="${id}" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${width} ${height}" width="${width}" height="${height}" role="img" aria-label="${escape(diagram.title)}">`,
		`<title>${escape(diagram.title)}</title>`,
		`<style>${style.join('')}</style>`,
		`<defs><marker id="${id}-arrow" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path class="td-arrow" d="M0,0 L10,5 L0,10 z"/></marker></defs>`,
		...parts,
		`</svg>`,
		'',
	].join('\n');
}

// ------------------------------------------------------------------------------------------------------------------

mkdirSync(output, { recursive: true });
const wanted = item => only.length === 0 || only.includes(item.name);

for (const item of diagrams.filter(wanted)) {
	writeFileSync(join(output, `${item.name}.svg`), diagram(item));
	console.log(`Wrote ${item.name}.svg`);
}

// Takes a screenshot of the plan page. On a CI provider, baun writes the page without opening it.
function plan() {
	capture({ args: ['Pack', '--plan'], env: { CI: 'true' } });

	const browser = [
		process.env.CHROME,
		'C:/Program Files/Google/Chrome/Application/chrome.exe',
		'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe',
		'/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
		'/usr/bin/google-chrome',
		'/usr/bin/chromium',
	].find(path => path && existsSync(path));

	if (!browser) throw new Error('Chrome or Edge not found. Set CHROME to the path of the browser.');

	execFileSync(browser, [
		'--headless=new',
		'--disable-gpu',
		'--hide-scrollbars',
		'--force-device-scale-factor=2',
		'--window-size=1100,480',
		`--screenshot=${join(output, 'plan.png')}`,
		pathToFileURL(join(sample, '.baun', 'temp', 'plan.html')).href,
	], { stdio: 'ignore' });

	console.log('Wrote plan.png');
}

const shots = screenshots.filter(wanted);
const planWanted = only.length === 0 || only.includes('plan');

if (shots.length > 0 || planWanted) {
	build(join(docs, 'scripts', 'capture'));
	build(join(sample, 'build'));
	build(join(repository, 'src', 'Baun.Cli'));

	// Builds the app of the sample, so screenshots that skip Compile can run it.
	capture({ args: ['Compile'] });

	if (planWanted) plan();

	const configureFile = join(sample, 'build', 'Build.Configure.cs');
	const configure = readFileSync(configureFile, 'utf8');
	const cliFolder = mkdtempSync(join(tmpdir(), 'baun-tutorial-'));

	try {
		for (const screenshot of shots) {
			let text;

			if (screenshot.logging) {
				try {
					writeFileSync(configureFile, configure.replace(/(\.MinimumLevel\(LogLevel\.Information\))/, `$1\n            ${screenshot.logging}`));
					build(join(sample, 'build'));
					text = capture(screenshot, cliFolder);
				} finally {
					writeFileSync(configureFile, configure);
					build(join(sample, 'build'));
				}
			} else {
				text = capture(screenshot, cliFolder);
			}

			writeFileSync(join(output, `${screenshot.name}.svg`), terminal(screenshot, text));
			console.log(`Wrote ${screenshot.name}.svg`);
		}
	} finally {
		rmSync(cliFolder, { recursive: true, force: true });
	}
}
