# DEPLOYMENT & INSTALLATION GUIDE

## For End Users (Non-Developers)

### Prerequisites
1. **Windows Operating System**: Windows 10 or later (64-bit recommended)
2. **.NET 6.0 Desktop Runtime**: Download from https://dotnet.microsoft.com/download/dotnet/6.0
   - Click "Download .NET Desktop Runtime" (NOT SDK)
   - Run the installer
   - Restart computer if prompted

### Installation Steps

#### Method 1: Using Pre-built Executable (Recommended)
1. Copy the entire application folder to your computer (e.g., `C:\PrimeWeighPC\`)
2. Ensure the following files are present:
   - `PrimeWeighSystem.exe`
   - `PrimeWeighSystem.dll`
   - `System.Data.SQLite.dll`
   - All other DLL files

3. Double-click `PrimeWeighSystem.exe` to run

#### Method 2: Build from Source
1. Install .NET 6.0 SDK from https://dotnet.microsoft.com/download/dotnet/6.0
2. Double-click `build-and-run.bat`
3. Wait for build to complete
4. Application will start automatically

### First Run
1. Application creates database file automatically
2. Default items and customers are loaded
3. Main weighing form appears

### Desktop Shortcut (Optional)
1. Right-click on `PrimeWeighSystem.exe`
2. Select "Create Shortcut"
3. Drag shortcut to Desktop
4. Rename to "Prime Weigh PC"

---

## For Developers

### Development Environment Setup

#### Required Software
1. **Visual Studio 2022** (Community, Professional, or Enterprise)
   - Workload: ".NET Desktop Development"
   - OR **Visual Studio Code** with C# extension

2. **.NET 6.0 SDK**
   - Download: https://dotnet.microsoft.com/download/dotnet/6.0
   - Install SDK (not just runtime)

#### Opening the Project

**In Visual Studio 2022:**
1. File → Open → Project/Solution
2. Browse to `PrimeWeighSystem.csproj`
3. Click Open
4. Solution Explorer shows all files

**In Visual Studio Code:**
1. File → Open Folder
2. Select the project folder
3. Install C# extension if prompted
4. Press Ctrl+Shift+B to build

### Building the Project

#### Command Line
```bash
# Restore dependencies
dotnet restore

# Build in Debug mode
dotnet build

# Build in Release mode
dotnet build -c Release

# Run the application
dotnet run

# Clean build artifacts
dotnet clean
```

#### Visual Studio
- Build → Build Solution (Ctrl+Shift+B)
- Debug → Start Debugging (F5)
- Debug → Start Without Debugging (Ctrl+F5)

### Project Dependencies
- **System.Data.SQLite.Core** (v1.0.118): SQLite database engine
- **.NET 6.0 Windows Desktop Runtime**: WinForms support

All dependencies are managed via NuGet and will be automatically downloaded.

---

## Publishing for Distribution

### Creating Standalone Executable

#### Method 1: Self-Contained Deployment (No .NET Required)
```bash
# Windows x64
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true

# Windows x86 (32-bit)
dotnet publish -c Release -r win-x86 --self-contained true -p:PublishSingleFile=true
```

Output location: `bin\Release\net6.0\win-x64\publish\`

**Advantages:**
- No .NET runtime installation needed
- Single EXE file (larger size ~70-100 MB)
- Works on any Windows machine

#### Method 2: Framework-Dependent Deployment (Smaller Size)
```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

**Advantages:**
- Smaller file size (~5-10 MB)
- Requires .NET 6.0 Desktop Runtime on target machine

### Creating Installer (Optional)

#### Using Inno Setup (Free)
1. Download Inno Setup: https://jrsoftware.org/isinfo.php
2. Create installer script:

```inno
[Setup]
AppName=Prime Weigh PC
AppVersion=1.0.0
DefaultDirName={pf}\PrimeWeighPC
DefaultGroupName=Prime Weigh PC
OutputDir=Installer
OutputBaseFilename=PrimeWeighPC_Setup

[Files]
Source: "bin\Release\net6.0\win-x64\publish\*"; DestDir: "{app}"; Flags: recursesubdirs

[Icons]
Name: "{group}\Prime Weigh PC"; Filename: "{app}\PrimeWeighSystem.exe"
Name: "{commondesktop}\Prime Weigh PC"; Filename: "{app}\PrimeWeighSystem.exe"
```

3. Compile the script to create installer EXE

---

## Hardware Integration Setup

### Connecting Weighing Scale

#### Step 1: Physical Connection
1. Connect scale to computer using:
   - **RS-232 to USB adapter** (most common)
   - **Direct RS-232 port** (older computers)
   - **Bluetooth serial** (some modern scales)

2. Wait for Windows to install drivers
3. Note the COM port number (e.g., COM3)
   - Check: Device Manager → Ports (COM & LPT)

#### Step 2: Configure Scale Settings
Most scales have internal settings accessible via buttons or menu:
- **Baud Rate**: Set to 9600
- **Data Format**: Continuous or On-Demand
- **Output Format**: ASCII with units (e.g., "150.50 kg")

#### Step 3: Configure Application
1. Launch Prime Weigh PC
2. Click "Port Set"
3. Select detected COM port
4. Set matching baud rate (9600)
5. Click "Connect"
6. Test with "Simulate Weight"

### Supported Scale Brands
Tested with:
- Avery Weigh-Tronix
- Mettler Toledo
- A&D Weighing
- CAS Scale
- Generic RS-232 scales

### Troubleshooting Connection

**Scale not detected:**
- Check USB cable connection
- Verify drivers installed (Device Manager)
- Try different USB port
- Restart computer

**Getting random characters:**
- Wrong baud rate → Try 4800, 9600, 19200
- Wrong parity setting
- Cable issue → Replace cable

**No weight reading:**
- Scale in sleep mode → Wake up scale
- Scale requires command → Send print command
- Check RX/TX not reversed (uncommon)

---

## Database Management

### Backup Database
```bash
# Copy database file
copy PrimeWeighData.db PrimeWeighData_backup_2024-01-15.db
```

### Restore Database
```bash
# Replace with backup
copy PrimeWeighData_backup_2024-01-15.db PrimeWeighData.db
```

### Database Location
- Default: Same folder as EXE
- File: `PrimeWeighData.db`

### Migrate to New Computer
1. Copy entire application folder
2. Include `PrimeWeighData.db` file
3. Run on new computer

---

## Network Deployment (Optional)

### Shared Database Setup
1. Place `PrimeWeighData.db` on network drive (e.g., `\\server\share\`)
2. Edit `DatabaseHelper.cs`:
   ```csharp
   dbPath = @"\\server\share\PrimeWeighData.db";
   ```
3. Rebuild application
4. Deploy to multiple computers

**Note**: SQLite has limited multi-user support. For heavy multi-user scenarios, consider migrating to SQL Server or MySQL.

---

## Security Considerations

### Password Protection (Future Enhancement)
Currently, the application does not have login authentication. To add:
1. Create Users table in database
2. Add login form
3. Implement password hashing
4. Add user role management

### Database Encryption
For sensitive data, consider:
1. Using SQLCipher for encrypted SQLite
2. Implementing field-level encryption
3. Storing database on encrypted drive

---

## Performance Optimization

### Large Database (10,000+ entries)
1. Add indexes to database:
   ```sql
   CREATE INDEX idx_entryno ON WeighingEntries(EntryNo);
   CREATE INDEX idx_vehicleno ON WeighingEntries(VehicleNo);
   CREATE INDEX idx_entrydate ON WeighingEntries(EntryDate);
   ```

2. Implement pagination in database view
3. Add date-range filters for reports

### Slow Serial Port Response
1. Increase ReadTimeout in SerialPortHelper
2. Reduce polling frequency
3. Use hardware handshaking if supported

---

## Customization Guide

### Change Company Name
Edit `MainForm.Designer.cs`:
```csharp
this.lblHeader.Text = "YOUR COMPANY NAME - WEIGHING SYSTEM";
```

### Change Starting Entry Number
Edit `DatabaseHelper.cs` → `GetNextEntryNo()`:
```csharp
return "2000"; // Change from 1001 to 2000
```

### Add New Fields
1. Add column to database table
2. Add UI control in MainForm.Designer.cs
3. Add to WeighingEntry class
4. Update Save/Load methods

### Change Colors
See README.md "Customization" section

---

## Support & Maintenance

### Log Files
Currently, no log files are generated. To add logging:
1. Install NLog NuGet package
2. Configure logging in Program.cs
3. Log errors and operations

### Regular Maintenance
- **Weekly**: Backup database
- **Monthly**: Check disk space
- **Quarterly**: Review and archive old entries
- **Yearly**: Update .NET runtime if needed

### Getting Help
1. Check README.md
2. Review inline code comments
3. Test with "Simulate Weight" feature
4. Check Windows Event Viewer for errors

---

## License & Distribution

This software is provided as-is for demonstration and educational purposes.
Modify and distribute as needed for your business requirements.

No warranty is provided. Use at your own risk.

---

## Version Control Recommendations

For teams, use Git:
```bash
git init
git add .
git commit -m "Initial commit - Prime Weigh PC v1.0.0"
git remote add origin <repository-url>
git push -u origin main
```

Add `.gitignore`:
```
bin/
obj/
*.db
*.user
.vs/
```

This keeps database and build artifacts out of version control.
