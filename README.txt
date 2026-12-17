SLAC BUCKS - Kiosk System for Coffee Shop Business
C# Windows Forms (.NET Framework 4.8)

HOW TO OPEN
1. Open SlacBucksKiosk.sln in Visual Studio 2019 or 2022
   (needs the ".NET desktop development" workload).
2. Press F5 (Start) to build and run.

STAFF LOGIN
On the Welcome screen click "Staff Login" (or press Ctrl+Shift+A).

  Super Admin   username: superadmin   password: super123
  Admin         username: admin        password: admin123

Change these passwords in Settings after the first login.

DATA
Everything is saved as text files in the "Data" folder next to the .exe
(bin\Debug\Data when running from Visual Studio). The first run creates
the menu, inventory and about 11 months of sample orders so the
dashboard and reports have something to show. Sample orders can be
cleared in Super Admin > Backup > Clear All Orders.

Menu photos: log in as Super Admin, open Super Admin > Menu, select an
item and click "Choose Photo..." (PNG, JPG, BMP or GIF). The photo is
saved in Data\Images and shows on the kiosk right away. "Remove Photo"
goes back to the drawn picture. For a new item, choose the photo before
clicking "Add New Item". Items without a photo use a drawn picture.

NOTES
- Card payment is simulated (no real card terminal is connected).
- The receipt opens in print preview; turn on automatic printing in
  Settings if a printer is attached.
- Prices for pastries, sandwiches, cakes and add-ons are placeholders
  and can be changed in Super Admin > Menu.
