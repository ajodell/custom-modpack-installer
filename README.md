# Custom Modpack Installer

This application is meant to make the sharing and installation of homemade Minecraft modpacks simpler.
Installing individual mods for those unfamiliar with the process is a pain; installing a whole modpack 
with all its details is exponentially worse. The Installer fixes this by giving modpack creators a simple 
solution for easily hosting and disseminating their packs, in addition to removing the file system 
navigation and pack configurations players have to face. 

In terms of setup, the modpack distributor simply needs to open a GitHub repository that contains a couple 
things:

1. A file titled manifest.json
2. In the Releases section, the compressed modpack (in .zip or .tar.gz)

A sample setup for this repository can be found here:
https://github.com/ajodell/sample-modpack

## Manifest Setup

Below is the manifest used in the sample modpack repository linked above. The modpack creator must 
generate the SHA256 hash manually. It's not difficult, and Google provides good instructions on how 
to do so.

```{json}
{
  "name": "My Epic Modpack",
  "mc_version": "1.20.1",
  "mod_loader": "fabric",
  "mod_loader_version": "0.15.7",
  "download_url": "https://github.com/ajodell/sample-modpack/releases/download/v0.1.0/My-Epic-Modpack-v0.1.0.zip",
  "sha256": "2c4573039fb8c40a6425a121fda516e3488734156e8ba515a90c1541a7e33991",
  "recommended_ram_mb": 4096,
  "version": "0.1.0"
}
```

The Installer is planned to include the ability to optionally view a changelog, if a link is 
given. However, inclusion of a changelog URL in the manifest is optional, and omitting it 
will not cause issues.

```{json}
{
  "changelog_url": "https://github.com/YourUsername/my-modpack/blob/main/changelogs/1.0.0.md"
}
```
