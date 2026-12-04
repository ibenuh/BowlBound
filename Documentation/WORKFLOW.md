# BOWLBOUND

# Team Workflow

**Engine:** Unity 6  
**Unity Version:** 6000.3.23f1  
**Platform:** PC  
**Development Period:** 48 Hours

---

## 1. Team Members

| Member | Role |
|---|---|
| Kamu | Gameplay Programmer |
| Reyhan | Systems Programmer |
| Aulia | Artist |
| Rasya | UI/UX Designer |

---

## 2. Branch Strategy

Each team member must work on their assigned branch.

| Branch | Assigned Member | Responsibility |
|---|---|---|
| `main` | All members | Stable version |
| `programmer/gameplay` | Kamu | Player movement and abilities |
| `programmer/systems` | Reyhan | Game systems and puzzle logic |
| `artist/aulia` | Aulia | Art assets |
| `uiux/rasya` | Rasya | UI and UX assets |

**Important:** Never work directly on `main`.

---

## 3. Branch Responsibilities

### A. Gameplay Programmer

**Member:** Kamu  
**Branch:** `programmer/gameplay`

Main responsibilities:
- Player movement (left and right).
- Jump and double jump.
- Crawl mechanic.
- Claw mechanic.
- Player collision and physics.
- Player animation integration.
- Player interaction with objects.

Example commits:

```bash
git commit -m "feat: add player movement"
git commit -m "feat: implement double jump"
git commit -m "feat: add crawl mechanic"
git commit -m "fix: fix player collision"
```

### B. Systems Programmer

**Member:** Reyhan  
**Branch:** `programmer/systems`

Main responsibilities:
- Game state management.
- Food Bowl checkpoint system.
- Ability sacrifice logic.
- Ability availability management.
- Puzzle interaction logic.
- Stage progression.
- Restart and game state handling.

Example commits:

```bash
git commit -m "feat: implement food bowl checkpoint"
git commit -m "feat: add ability sacrifice system"
git commit -m "feat: implement stage progression"
```

### C. Artist

**Member:** Aulia  
**Branch:** `artist/aulia`

Main responsibilities:
- Civet character visual assets.
- Environment and platform assets.
- Background elements.
- Food Bowl visual assets.
- Ability icons.
- Visual effects and animations.

Example commits:

```bash
git commit -m "art: create civet character sprites"
git commit -m "art: create surreal environment assets"
git commit -m "art: create food bowl sprite"
```

### D. UI/UX Designer

**Member:** Rasya  
**Branch:** `uiux/rasya`

Main responsibilities:
- Main menu design.
- Pause menu design.
- HUD layout.
- Ability selection interface.
- Food Bowl sacrifice selection interface.
- Interaction prompts.
- UI visual consistency.

Example commits:

```bash
git commit -m "ui: design main menu"
git commit -m "ui: create ability selection interface"
git commit -m "ui: add player HUD"
```

---

## 4. Daily Git Workflow

All team members must follow this workflow when starting and finishing their work.

### A. Before Starting Work

Open PowerShell in the BOWLBOUND project folder.

Check your current branch:

```bash
git branch --show-current
```

### Branch Commands for Each Member

**1. Kamu**

Role: Gameplay Programmer  
Branch: `programmer/gameplay`

```bash
git switch programmer/gameplay
git pull origin programmer/gameplay
```

**2. Reyhan**

Role: Systems Programmer  
Branch: `programmer/systems`

```bash
git switch programmer/systems
git pull origin programmer/systems
```

**3. Aulia**

Role: Artist  
Branch: `artist/aulia`

```bash
git switch artist/aulia
git pull origin artist/aulia
```

**4. Rasya**

Role: UI/UX Designer  
Branch: `uiux/rasya`

```bash
git switch uiux/rasya
git pull origin uiux/rasya
```

Always use your own assigned branch.

### B. First Time Creating a Branch

If your assigned branch does not exist yet, create it from the latest `main`.

Example for Gameplay Programmer:

```bash
git switch main
git pull origin main
git switch -c programmer/gameplay
git push -u origin programmer/gameplay
```

Replace the branch name according to your assigned role.

Only create a branch once. If it already exists on GitHub, use `git switch` to access it instead.

### C. After Finishing Work

Check your modified files:

```bash
git status
```

Stage your changes:

```bash
git add .
```

Create a commit:

```bash
git commit -m "feat: describe your changes"
```

Push your branch to GitHub.

Example for Gameplay Programmer:

```bash
git push origin programmer/gameplay
```

Replace the branch name with your own assigned branch.

### D. Getting Updates During Development

If another team member has pushed new changes to your branch, retrieve them using:

```bash
git pull origin your-branch-name
```

Example:

```bash
git pull origin programmer/gameplay
```

Check `git status` before pulling. Commit or safely stash your uncommitted work first.

---

## 5. Pull Request Workflow

When a feature or task is ready to be integrated into the stable version:

1. Push your branch to GitHub.
2. Open the BOWLBOUND repository.
3. Go to Pull Requests.
4. Select New Pull Request.
5. Set `base` to `main`.
6. Set `compare` to your working branch.
7. Review the changed files.
8. Request another team member to review.
9. Merge after approval.

Example:

`programmer/gameplay` → `main`

Never push directly to `main`.

---

## 6. Git Rules

1. Never work directly on `main`.
2. Pull before starting work.
3. Commit changes regularly.
4. Use clear and descriptive commit messages.
5. Review changes before merging.
6. Never delete Unity `.meta` files manually.
7. Never commit `Library`, `Temp`, `Obj`, or `Logs`.
8. Do not force push to shared branches.
9. Coordinate before editing shared Unity scenes or project settings.
10. Never overwrite another team member's work.

---

## 7. Commit Convention

| Prefix | Purpose |
|---|---|
| `feat:` | New feature |
| `fix:` | Bug fix |
| `art:` | Art assets |
| `ui:` | UI changes |
| `docs:` | Documentation |
| `chore:` | Project maintenance |

Examples:

```bash
git commit -m "feat: add double jump"
git commit -m "fix: fix player collision"
git commit -m "art: add civet character sprites"
git commit -m "ui: add player HUD"
git commit -m "docs: update game design document"
```

---

## 8. Unity Collaboration Rules

1. Coordinate before editing the same scene or prefab.
2. Keep Unity `.meta` files when moving or modifying assets.
3. Do not commit generated folders such as `Library`, `Temp`, `Obj`, and `Logs`.
4. Test scenes and prefabs after pulling changes.
5. Inform the team when changing shared project settings.
6. Avoid editing the same Unity scene simultaneously.
7. Ensure assets and scripts are properly integrated before merging.

---

## 9. Development Priority

1. Create and configure the Unity project.
2. Implement player movement.
3. Implement jumping and other player abilities.
4. Implement Food Bowl interaction.
5. Implement the ability sacrifice system.
6. Build puzzles across five progression stages in one continuous environment.
7. Implement UI and audio.
8. Testing, bug fixing, and final PC build.

---

## 10. Project Scope

BOWLBOUND is a 2D puzzle platformer set in one continuous surreal environment.

The game uses five progression stages, not five separate worlds or environments.

The central gameplay mechanic is sacrificing one available ability at each Food Bowl checkpoint to continue progressing.

All development should follow the approved Game Design Document.