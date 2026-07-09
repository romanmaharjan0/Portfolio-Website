HOBBY / TRAVEL PHOTOS
=====================

Your real photos are served straight from your personal folder — they are NOT
copied into the project. The app maps this folder:

    E:\images for portfolio      (set in appsettings.json -> ExternalImages:Path)

to the web path "/photos". So the file:

    E:\images for portfolio\FB_IMG_1766667737377.jpg

is shown on the site at:

    /photos/FB_IMG_1766667737377.jpg

Currently wired up (see Data/SeedData.cs):
  Football:    FB_IMG_1766667737377.jpg, FB_IMG_1720430888215.jpg
  Basketball:  FB_IMG_1688827108221.jpg
  Traveling:   20250809_064017-ANIMATION.gif (also the hero photo),
               Screenshot_20231112-163005_Instagram.jpg,
               20250619_090346.jpg

Notes
- If you move or rename that folder, update ExternalImages:Path in appsettings.json.
- IMG_2608.HEIC was skipped — browsers can't display HEIC. Convert it to JPG/PNG
  and add it if you want to use it.
- To add/remove photos or change which ones appear, edit Data/SeedData.cs, then
  DELETE portfolio.db so the database re-seeds on the next run.
- Prefer to bundle images into the project instead? Copy them into this folder and
  change the paths in SeedData.cs from "/photos/..." to "/images/hobbies/...".
