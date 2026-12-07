PSX-Skyboxes-Sampler: 15 PS1-style skies
fcidade.com - fcidade.itch.io

This is the free sampler of the full pack.

WHAT IS IN THE FOLDERS

  panoramas/<look>/<sky>.png     equirectangular panorama, 1024 x 512, palette PNG
  cubemaps/<look>/<sky>/*.png    six faces, 256 x 256: px nx py ny pz nz (+X -X +Y -Y +Z -Z)

These are plain images, usable in any engine. A ready Godot 4 project is a separate download.

THE TWO LOOKS (one folder each)

  32-colours   32 colours, PS1 dither
  256-colours  256 colours, PS1 dither (like an 8-bit palette texture)

The dither is the 4x4 ordered pattern of the PlayStation GPU. The sky is baked on the six cube faces and the
panorama is cut from them, so the dither has the same size in every direction (no rings at the zenith).

SKIES
  clear-day: Clear day
  sunset: Sunset
  night: Night
  storm: Storm
  dawn: Dawn
  overcast: Overcast
  golden-hour: Golden hour
  twilight: Twilight
  moonlit-clouds: Moonlit clouds
  starry-night: Starry night
  cumulus-noon: Cumulus noon
  red-dusk: Red dusk
  full-moon: Full moon
  tropical-day: Tropical day
  rain-grey: Rain grey

ORIENTATION

  Y is up. The centre of the panorama looks down -Z, and the cube faces follow the OpenGL cubemap layout.
  Engines differ here, so if the sun is on the wrong side, turn the sky around the vertical axis.

USING THEM

  Use nearest (point) filtering, no mipmaps and no texture compression, or the dither blurs.
  Unity (not tested): import a panorama, Texture Shape 2D, Filter Mode Point, Generate Mip Maps off,
  Compression None, then a material with the Skybox/Panoramic shader (Mapping: Latitude Longitude Layout);
  the Rotation slider turns the sky. For Skybox/6 Sided you may have to swap or rotate faces.
  Godot 4: see the separate Godot download.

fcidade.itch.io
