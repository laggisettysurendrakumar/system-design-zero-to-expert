# Turn a checkout preview on or off without redeploying

A release can put new code on the server without showing it to everyone. A feature flag is a switch, like opening one trial lane at a station before opening it to all passengers. In this lab the experimental lane only changes the way a price is displayed. The fare itself stays the same, so a failed rollout does not modify booking or billing state.

## 1. Run the full walkthrough

Install .NET 10, Bash and Python 3. From the repository root:

```bash
bash hands-on-labs/csharp/22-feature-flags/check-local.sh
```

Expect three PASS lines for cohort targeting, the live kill switch, and restoration. The harness runs one C# process, changes a temporary JSON file twice, and verifies responses without restarting that process. The app chooses a free loopback port and prints it as `LAB_URL`.

## 2. Read the rule and the sample audience

[flags.json](flags.json) uses the Microsoft Feature Management configuration schema. `enabled` is the outer switch; `Microsoft.Targeting` evaluates exposure when it is on. Everyone in the synthetic Preview group is included except the explicit `paused` exclusion. Default rollout is 0%, so `regular` remains on the standard layout. Although `paused` belongs to Preview, exclusions win.

## 3. Evaluate the flag in the request

[Program.cs](Program.cs) sets a targeting context from a fixed sample profile and asks the real Microsoft Feature Management library to evaluate `FarePreview`. Both layouts return INR 750. The new branch merely formats that number. The response tells intermediaries not to store it, so a shared cache won't intentionally replay one sample audience's layout to another.

These URL profiles are purpose-built test data, not trusted identities. Flags control exposure, not authorization; real sensitive features still need authorization, and real targeting should use server-verified identities or cohorts, not a URL chosen by the caller.

## 4. Kill and restore without redeployment

The app uses the JSON configuration provider with reload enabled. [verify.py](verify.py) replaces the file atomically, avoiding partial JSON while the file is being written. With `enabled: false`, even the pilot gets the old layout. After restore, only the pilot gets the preview. The verifier allows time for the watcher. This is not an instantaneous or synchronized update across multiple replicas.

For manual use, run this from this folder, then copy the printed loopback URL and append `/quote/pilot` in a browser or curl:

```bash
work=$(mktemp -d)
cp flags.json "$work/flags.json"
printf 'Edit the file at %s\n' "$work/flags.json"
dotnet run --project FlagLab.csproj -- "$work/flags.json"
```

Try the `paused` and `regular` URLs as well. In another terminal, edit a sibling temporary copy to set `enabled` to false, then rename it over the current file. Refresh the pilot after a moment. Stop the process with Ctrl+C and remove the temporary folder with `rm -r -- "$work"` in the original shell.

**Practice:** Should hiding a button keep a user from calling its API? No. A feature flag can keep the new experience hidden, but authorization has to be enforced in the API too.

## What production would add

Use an authenticated configuration store and control who can change flags. Include approval/audit history, last-known-good semantics for invalid or unavailable configuration, metrics by variant and removal dates for temporary flags. This sample tests valid JSON changes in one process, not malformed update recovery, stable percentage bucketing across services or production configuration propagation. See the [Microsoft .NET feature management reference](https://learn.microsoft.com/en-us/azure/azure-app-configuration/feature-management-dotnet-reference).
