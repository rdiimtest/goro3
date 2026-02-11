# Branching Strategy: Trunk-Based Development

## Overview

This project follows **Trunk-Based Development**, where all developers commit to a single
branch (`main`) either directly or via short-lived feature branches.

Trunk-based development enables continuous integration and continuous delivery by keeping
the main branch always deployable. Feature flags are used to hide incomplete work.

## Branch Naming

| Branch Type | Pattern | Example | Lifetime |
|-------------|---------|---------|----------|
| Main | `main` | `main` | Permanent |
| Feature | `feature/{description}` | `feature/add-auth` | Hours to days |
| Bugfix | `fix/{description}` | `fix/null-check` | Hours |
| Release | `release/{version}` | `release/1.2.0` | Days (if needed) |

## Workflow

1. **Start work**: Create a feature branch from `main`
   ```bash
   git checkout main
   git pull origin main
   git checkout -b feature/my-feature
   ```

2. **Develop**: Make small, focused commits
   ```bash
   git add .
   git commit -m "feat: add user validation"
   ```

3. **Stay current**: Rebase frequently to avoid divergence
   ```bash
   git fetch origin
   git rebase origin/main
   ```

4. **Open PR**: Push and create pull request
   ```bash
   git push -u origin feature/my-feature
   ```

5. **Review & merge**: After approval and CI passes, squash merge to `main`

6. **Delete branch**: Clean up after merge

## Branch Protection Rules

The following rules are enforced on `main`:

- ✅ Require pull request before merging
- ✅ Require at least 1 approval
- ✅ Require status checks to pass (CI)
- ✅ Dismiss stale reviews on new commits
- ✅ No direct pushes

## Feature Flags

For incomplete features that need to be merged:

1. Wrap new code in feature flags
2. Merge to `main` with flag disabled
3. Enable flag when feature is complete
4. Remove flag after feature is stable

---

*This branching strategy was configured by [DPB](https://github.com/strali/dpb).*