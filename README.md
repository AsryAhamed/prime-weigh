# PRIME WEIGH PC DATA MANAGEMENT SYSTEM

A complete WinForms application for managing weighing scale data with database integration and hardware support.

## Features

### Core Functionality
- **Weighing Management**: First and second weighing support with automatic net weight calculation
- **Database Storage**: Local SQLite database for all weighing entries
- **Hardware Integration**: Serial port communication with digital weighing scales
- **Real-time Display**: Large digital weight display (green on black)
- **Master Data**: Item and customer management
- **Reports**: Date-range reports and data viewing
- **Data Operations**: Save, Update, Delete, and Search entries

### UI Components
- Professional industrial weighing machine interface
- Date and time display
- Multiple input fields with validation
- Operation buttons (Save, Print, Delete, Clear, Exit)
- Menu buttons (Database, Reports, Options, Port Settings, etc.)
- Double weighing checkbox for dual-weight operations

## System Requirements

### Software Requirements
- **.NET 6.0 or later** (with Windows Desktop Runtime)
- **Windows OS** (Windows 10 or later recommended)
- **Visual Studio 2022** or **Visual Studio Code** (for development)

### Hardware Requirements (Optional)
- **Digital Weighing Scale** with RS-232/USB serial output
- **COM Port** for scale connection

## Installation & Setup

### 1. Install .NET 6.0 SDK
Download and install from: https://dotnet.microsoft.com/download/dotnet/6.0

### 2. Install System.Data.SQLite
The project uses NuGet package `System.Data.SQLite.Core` version 1.0.118.
This will be automatically restored when you build the project.

### 3. Build the Project

#### Using Visual Studio:
1. Open `PrimeWeighSystem.csproj` in Visual Studio 2022
2. Right-click on the solution → Restore NuGet Packages
3. Build → Build Solution (F6)
4. Run the application (F5)

#### Using Command Line:
```bash
# Navigate to project directory
cd PrimeWeighSystem

# Restore NuGet packages
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

#### Using Visual Studio Code:
1. Open the project folder in VS Code
2. Install C# extension
3. Press Ctrl+Shift+B to build
4. Press F5 to run

## Project Structure

```
PrimeWeighSystem/
│
├── Program.cs                  # Application entry point
├── MainForm.cs                 # Main weighing form (logic)
├── MainForm.Designer.cs        # Main form UI design
├── DatabaseHelper.cs           # Database operations (SQLite)
├── SerialPortHelper.cs         # Serial port communication
├── DatabaseViewForm.cs         # Database viewer form
├── ReportsForm.cs             # Reports generation form
├── PortSettingsForm.cs        # Serial port configuration
├── PrimeWeighSystem.csproj    # Project file
└── README.md                  # This file
```

## Usage Guide

### First Time Setup

1. **Launch Application**: Run the application, it will automatically create the database file `PrimeWeighData.db`

2. **Configure Serial Port** (if using hardware scale):
   - Click "Port Set" button
   - Select your COM port
   - Set Baud Rate (typically 9600)
   - Set Parity to "None"
   - Set Data Bits to "8"
   - Set Stop Bits to "One"
   - Click "Connect"

3. **Test Without Hardware**:
   - Click "Port Set" → "Simulate Weight"
   - Enter a test weight value
   - Click "Simulate Weight" button

### Recording a Weighing Entry

1. **Enter Vehicle Details**:
   - Entry Date: Auto-filled with current date
   - Entry No: Auto-generated sequential number
   - Vehicle No: Enter vehicle registration number
   - Item: Select from dropdown (Rice, Wheat, Sugar, etc.)
   - Customer: Select from dropdown

2. **First Weighing**:
   - Select "First Weighing" from Operation Type
   - First Weight will auto-fill from scale OR enter manually
   - Click "Save"

3. **Second Weighing** (if required):
   - Check "Enable Double Weighing"
   - Select "Second Weighing" from Operation Type
   - Search for the entry using Entry Number
   - Second Weight will auto-fill from scale OR enter manually
   - Net Weight is automatically calculated
   - Click "Save"

### Database Operations

- **View All Entries**: Click "Database" button
- **Search Entry**: Enter Entry No and click "Search"
- **Delete Entry**: Load entry first, then click "Delete"
- **Clear Form**: Click "Clear" to reset all fields

### Reports

1. Click "Reports" button
2. Select report type:
   - All Entries
   - Date Range Report
   - Vehicle-wise Report
   - Item-wise Report
   - Customer-wise Report
3. Set date range (if applicable)
4. Click "Generate"
5. Export or Print as needed

## Database Schema

### WeighingEntries Table
```sql
EntryID         INTEGER PRIMARY KEY AUTOINCREMENT
EntryDate       TEXT NOT NULL
EntryNo         TEXT NOT NULL
VehicleNo       TEXT NOT NULL
Item            TEXT NOT NULL
Customer        TEXT NOT NULL
InTime          TEXT NOT NULL
InDate          TEXT NOT NULL
FirstWeight     REAL NOT NULL
SecondWeight    REAL
NetWeight       REAL
Remarks         TEXT
OperationType   TEXT NOT NULL
CreatedAt       DATETIME DEFAULT CURRENT_TIMESTAMP
```

### Items Table
```sql
ItemID          INTEGER PRIMARY KEY AUTOINCREMENT
ItemName        TEXT UNIQUE NOT NULL
```

### Customers Table
```sql
CustomerID      INTEGER PRIMARY KEY AUTOINCREMENT
CustomerName    TEXT UNIQUE NOT NULL
```

## Hardware Integration

### Supported Scales
This application supports most digital weighing scales with serial output that transmit weight data in the following formats:
- Plain numeric values (e.g., "150.50\r\n")
- Values with units (e.g., "150.50 kg\r\n")
- Most RS-232 protocol scales

### Serial Port Configuration
Common settings for weighing scales:
- **Baud Rate**: 9600 (most common), 4800, 19200
- **Parity**: None
- **Data Bits**: 8
- **Stop Bits**: 1
- **Handshake**: None

### Testing Without Hardware
Use the "Simulate Weight" feature in Port Settings to test the application without a physical scale.

## Troubleshooting

### Database Issues
**Problem**: Database file not found
**Solution**: The application will automatically create `PrimeWeighData.db` in the application directory on first run.

**Problem**: Database locked error
**Solution**: Close any other applications that might be accessing the database file.

### Serial Port Issues
**Problem**: COM port not available
**Solution**: 
- Check if scale is properly connected
- Ensure correct drivers are installed
- Use Device Manager to verify COM port
- Try "Simulate Weight" for testing

**Problem**: No weight reading
**Solution**:
- Verify scale is powered on
- Check serial cable connections
- Verify baud rate and port settings match scale configuration
- Some scales require a "print" command to send weight

### Build Issues
**Problem**: SQLite package not found
**Solution**: Run `dotnet restore` to restore NuGet packages

**Problem**: .NET SDK not found
**Solution**: Install .NET 6.0 SDK from Microsoft website

## Customization

### Adding New Items
Edit `DatabaseHelper.cs` → `InsertDefaultData()` method → Add items to `defaultItems` array

### Adding New Customers
Edit `DatabaseHelper.cs` → `InsertDefaultData()` method → Add customers to `defaultCustomers` array

### Changing Colors/Fonts
Edit `MainForm.Designer.cs` to customize:
- Header colors: `Color.FromArgb(25, 55, 109)`
- Weight display: `Color.Lime` on `Color.Black`
- Button colors: Customize individual button BackColor

### Digital Display Font
The weight display uses "Digital-7" font family. If not available, it will fallback to Arial Bold.

## License
This is a demonstration project. Modify and use as needed for your weighing system requirements.

## Support
For issues or questions:
1. Check this README
2. Review the inline code comments
3. Test with "Simulate Weight" feature

## Version History
- **v1.0.0** (2024) - Initial release
  - Basic weighing operations
  - SQLite database integration
  - Serial port support
  - Reports and database viewing
  - Double weighing support

## Credits
Developed as a complete weighing scale management solution for industrial and commercial applications.
