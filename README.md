# Spøttrup Borg VR Tour

A VR tour of the medieval Danish castle [Spøttrup Borg](https://www.spottrupborg.dk/) for Meta Quest 3. The rooms are made from 360 videos with Gaussian Splatting.

The castle has narrow hallways and steep spiral staircases, and the building is protected. The tour is an attempt to show the rooms to people with reduced mobility, who can't get to them.

![The courtyard of Spøttrup Borg as a Gaussian Splat](https://madsbisgaard.com/blog/assets/images/spottrup-borg-courtyard-splat.webp)

## The tour

- Five rooms: the bridge, the courtyard, the great hall, the audience hall and the chapel
- Teleport around with the controllers
- Go from room to room with a panel
- Select a glowing orb to open an information panel

This is a student prototype from VIA University College, autumn 2026. The information panels only have placeholder text. Read [how it was made](https://madsbisgaard.com/blog/articles/semester-project-3/spottrup-borg-vr-tour-gaussian-splatting) on the blog.

## Try it

Download the APK from [Releases](https://github.com/Mekkermb/spottrup-vr-tour-guide/releases/latest) and follow the install steps there. You don't need Unity, only a Meta Quest 3 in developer mode.

## Build it yourself

You need:

- A Meta Quest 3 in developer mode
- Unity 6000.6.11f1 with Android Build Support
- [Git LFS](https://git-lfs.com/)

1. Clone the repository. The splats take up about 2.7 GB:

   ```sh
   git lfs install
   git clone https://github.com/Mekkermb/spottrup-vr-tour-guide.git
   ```

2. Open the folder in Unity. The packages are downloaded automatically.
3. Open **File > Build Profiles**, choose **Meta Quest** and switch to it.
4. Connect the headset and press **Build And Run**.

The first visit to each room takes longer, because the app copies the splat to the headset's storage.

If you only want to read the code, turn off the LFS download before you clone. In PowerShell:

```powershell
$env:GIT_LFS_SKIP_SMUDGE = 1
```

## Project structure

| Folder | Content |
|---|---|
| `Assets/Scenes/Rooms` | One scene for each room |
| `Assets/Scripts` | Teleporting, info orbs, room panels and the GPU boost |
| `Assets/GsplatLod` | LOD settings, including the ones for Quest 3 |
| `Assets/StreamingAssets` | The splats, converted to LOD |
| `Assets/SplatPreviews` | Smaller versions of the splats, used to show the rooms in the Unity editor |

## Built with

- Unity with URP, OpenXR and the XR Interaction Toolkit
- [A fork](https://github.com/Mekkermb/mobile-xr-3dgs) of [mobile-xr-3dgs](https://github.com/oshimu/mobile-xr-3dgs) by oshimu, which draws the splats with LOD on the headset
- [A fork](https://github.com/Mekkermb/UnitySplats) of [UnitySplats](https://github.com/arloopa/UnitySplats) by Arloopa, which shows the splats in the editor
- [freegaussian.ai](https://www.freegaussian.ai/), which trained the splats from the 360 videos
