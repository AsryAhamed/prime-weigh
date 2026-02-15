# QUICK START GUIDE - Prime Weigh PC

## Getting Started in 5 Minutes

### Step 1: Build the Application
```bash
# Open terminal/command prompt in the project folder
dotnet restore
dotnet build
dotnet run
```

### Step 2: First Launch
- Application will automatically create the database
- Default items and customers will be loaded
- Main form will open

### Step 3: Test Without Hardware
1. Click **"Port Set"** button
2. Enter test weight (e.g., 150.50) in the text box
3. Click **"Simulate Weight"** button
4. You'll see the weight appear in the main form's digital display

### Step 4: Record Your First Entry
1. **Entry No**: Already filled (auto-generated)
2. **Vehicle No**: Enter "ABC-1234"
3. **Item**: Select "Rice" from dropdown
4. **Customer**: Select "ABC Industries" from dropdown
5. **Operation Type**: Select "First Weighing"
6. **First Weight**: Should be auto-filled from simulated weight, or enter "150.50"
7. Click **"SAVE"** button

### Step 5: View Your Entry
1. Click **"Database"** button
2. You'll see your saved entry in the grid
3. Click **"Close"** to return to main form

### Step 6: Second Weighing (Optional)
1. Check the **"Enable Double Weighing"** checkbox
2. **Operation Type**: Select "Second Weighing"
3. **Entry No**: Enter the previous entry number
4. Click **"Search"** to load the entry
5. Simulate weight: Go to Port Set → Enter "200.50" → Simulate Weight
6. **Second Weight**: Should show "200.50"
7. **Net Weight**: Automatically calculated (200.50 - 150.50 = 50.00)
8. Click **"SAVE"** to update

## Common Operations

### Search an Entry
```
Entry No field → Type entry number → Click "Search" button
```

### Delete an Entry
```
Search entry first → Click "DELETE" button → Confirm
```

### Clear Form
```
Click "CLEAR" button → All fields reset
```

### Generate Report
```
"Reports" button → Select date range → Click "Generate"
```

## Default Data Loaded

**Items:**
- Rice, Wheat, Sugar, Cement, Sand, Gravel, Coal, Iron Ore

**Customers:**
- ABC Industries, XYZ Corporation, Global Traders, Prime Suppliers, Metro Logistics

## Keyboard Shortcuts
- **F5** in Visual Studio: Run application
- **Tab**: Navigate between fields
- **Enter** on Save button: Save entry

## File Locations
- **Database**: `PrimeWeighData.db` (in application folder)
- **Executable**: `bin/Debug/net6.0/PrimeWeighSystem.exe`

## Tips
1. Entry numbers auto-increment starting from 1001
2. Net weight = |Second Weight - First Weight|
3. Double weighing is optional - uncheck for single weighing
4. Use "Simulate Weight" for testing without a physical scale
5. Database is created automatically on first run

## If Something Goes Wrong
- **Clear button not working?** It's working, just resets all fields
- **Can't save?** Check all required fields are filled
- **No COM ports?** Use "Simulate Weight" feature instead
- **Database error?** Close and restart application

## Next Steps
1. Connect your actual weighing scale (if available)
2. Configure correct COM port settings
3. Add your own items and customers to the database
4. Customize colors and fonts in MainForm.Designer.cs
5. Add more reports in ReportsForm.cs

## Need Help?
Check the full README.md for detailed documentation.
