# Adding real menu photos

The site works right now with a branded placeholder graphic for every item —
nothing looks broken without real photos. To swap in real ones:

1. **Get photos you're actually allowed to use.** Either:
   - Photos you or your group took of the real Café101 counter/food, or
   - Free-license stock photos from **unsplash.com** or **pexels.com**
     (both are free for this kind of use — check the item's specific license
     if you're unsure). Don't hotlink external image URLs directly into the
     site; download the file and add it here.

2. **Save the image into this folder** (`Content/Images/menu/`), named
   however you like, e.g. `chicken-burger.jpg`. Keep images roughly
   landscape/square and under ~300KB each so pages stay fast.

3. **Point the menu item at it** in SQL Server Management Studio:
   ```sql
   UPDATE MenuItems SET ImagePath = 'chicken-burger.jpg' WHERE Name = 'Chicken Burger';
   ```
   Leave `ImagePath` as `NULL` for any item you don't have a photo for yet —
   it'll keep showing the placeholder gracefully, no code changes needed.

That's it — Menu.aspx and the Home page featured section both already read
this column and fall back to the placeholder automatically if the image is
missing or fails to load.
