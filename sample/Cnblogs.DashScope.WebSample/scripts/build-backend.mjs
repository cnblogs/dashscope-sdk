// Publishes the .NET WebAssembly backend and stages its runtime files under public/_framework,
// where the Angular build picks them up as regular static assets.
// Usage: node scripts/build-backend.mjs [Debug|Release]
import { spawnSync } from 'node:child_process';
import { cpSync, existsSync, readdirSync, rmSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const configuration = process.argv[2] === 'Release' ? 'Release' : 'Debug';
const here = dirname(fileURLToPath(import.meta.url));
const workspace = dirname(here);
const backendProject = join(workspace, '..', 'Cnblogs.DashScope.WebSample.Backend');
const targetFramework = 'net10.0';
const frameworkSource = join(
  backendProject,
  'bin',
  configuration,
  targetFramework,
  'publish',
  'wwwroot',
  '_framework',
);
const frameworkTarget = join(workspace, 'public', '_framework');

// The hashed file names of the runtime change with every build and the publish output keeps the
// files of the earlier runs: start from an empty directory, or stale assemblies reach the site.
clearDirectory(frameworkSource);
const publish = spawnSync('dotnet', ['publish', backendProject, '-c', configuration], {
  stdio: 'inherit',
});
if (publish.status !== 0) {
  process.exit(publish.status ?? 1);
}

if (existsSync(frameworkSource) === false) {
  console.error(`Publish produced no runtime files at ${frameworkSource}`);
  process.exit(1);
}

clearDirectory(frameworkTarget);
cpSync(frameworkSource, frameworkTarget, { recursive: true });
console.log(`Staged ${configuration} runtime files -> ${frameworkTarget}`);

/** Removes the directory; a running `ng serve` keeps a handle on public/, then only its content goes. */
function clearDirectory(directory) {
  const options = { recursive: true, force: true, maxRetries: 5, retryDelay: 200 };
  try {
    rmSync(directory, options);
  } catch (error) {
    if ((error.code !== 'EPERM' && error.code !== 'EBUSY') || existsSync(directory) === false) {
      throw error;
    }
    for (const entry of readdirSync(directory)) {
      rmSync(join(directory, entry), options);
    }
  }
}
