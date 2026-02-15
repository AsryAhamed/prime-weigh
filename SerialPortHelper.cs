using System;
using System.IO.Ports;
using System.Text;

namespace PrimeWeighSystem
{
    /// <summary>
    /// Serial Port Helper class for communicating with weighing scale hardware
    /// Handles reading weight data from digital scales via COM port
    /// </summary>
    public class SerialPortHelper
    {
        private SerialPort serialPort;
        private bool isConnected = false;
        private StringBuilder receivedData = new StringBuilder();

        // Event handler for weight data received
        public event EventHandler<WeightDataEventArgs> WeightDataReceived;

        public bool IsConnected => isConnected;

        /// <summary>
        /// Initialize serial port with specified settings
        /// </summary>
        public SerialPortHelper()
        {
            serialPort = new SerialPort();
        }

        /// <summary>
        /// Open serial port connection to weighing scale
        /// </summary>
        /// <param name="portName">COM port name (e.g., "COM1")</param>
        /// <param name="baudRate">Baud rate (default: 9600)</param>
        /// <param name="parity">Parity (default: None)</param>
        /// <param name="dataBits">Data bits (default: 8)</param>
        /// <param name="stopBits">Stop bits (default: One)</param>
        public bool OpenPort(string portName, int baudRate = 9600, Parity parity = Parity.None, 
                            int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            try
            {
                // Close existing connection if open
                if (serialPort.IsOpen)
                {
                    ClosePort();
                }

                // Configure serial port
                serialPort.PortName = portName;
                serialPort.BaudRate = baudRate;
                serialPort.Parity = parity;
                serialPort.DataBits = dataBits;
                serialPort.StopBits = stopBits;
                serialPort.Handshake = Handshake.None;
                serialPort.ReadTimeout = 500;
                serialPort.WriteTimeout = 500;

                // Attach data received event handler
                serialPort.DataReceived += SerialPort_DataReceived;

                // Open the port
                serialPort.Open();
                isConnected = true;

                return true;
            }
            catch (Exception ex)
            {
                isConnected = false;
                throw new Exception($"Error opening serial port: {ex.Message}");
            }
        }

        /// <summary>
        /// Close serial port connection
        /// </summary>
        public void ClosePort()
        {
            try
            {
                if (serialPort != null && serialPort.IsOpen)
                {
                    serialPort.DataReceived -= SerialPort_DataReceived;
                    serialPort.Close();
                }
                isConnected = false;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error closing serial port: {ex.Message}");
            }
        }

        /// <summary>
        /// Event handler for data received from serial port
        /// </summary>
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // Read available data from serial port
                string data = serialPort.ReadExisting();
                receivedData.Append(data);

                // Check if we have a complete data packet (usually ends with \r or \n)
                string completeData = receivedData.ToString();
                if (completeData.Contains("\r") || completeData.Contains("\n"))
                {
                    // Extract weight value from the data
                    double weight = ParseWeightData(completeData);

                    // Clear the buffer
                    receivedData.Clear();

                    // Raise event with parsed weight data
                    WeightDataReceived?.Invoke(this, new WeightDataEventArgs { Weight = weight, RawData = completeData });
                }
            }
            catch (Exception ex)
            {
                // Handle any parsing errors silently or log them
                receivedData.Clear();
            }
        }

        /// <summary>
        /// Parse weight data from raw serial data
        /// Different scales may have different data formats
        /// This method attempts to extract numeric weight value
        /// </summary>
        private double ParseWeightData(string rawData)
        {
            try
            {
                // Remove common characters and whitespace
                string cleanData = rawData.Trim().Replace("\r", "").Replace("\n", "")
                                          .Replace("kg", "").Replace("KG", "")
                                          .Replace("lb", "").Replace("LB", "")
                                          .Replace("g", "").Replace("G", "");

                // Remove any non-numeric characters except decimal point and minus sign
                StringBuilder numericString = new StringBuilder();
                bool decimalPointFound = false;
                bool minusFound = false;

                foreach (char c in cleanData)
                {
                    if (char.IsDigit(c))
                    {
                        numericString.Append(c);
                    }
                    else if (c == '.' && !decimalPointFound)
                    {
                        numericString.Append(c);
                        decimalPointFound = true;
                    }
                    else if (c == '-' && !minusFound && numericString.Length == 0)
                    {
                        numericString.Append(c);
                        minusFound = true;
                    }
                }

                // Try to parse the numeric string
                string finalString = numericString.ToString();
                if (!string.IsNullOrEmpty(finalString))
                {
                    if (double.TryParse(finalString, out double weight))
                    {
                        return Math.Abs(weight); // Return absolute value
                    }
                }

                return 0.0;
            }
            catch
            {
                return 0.0;
            }
        }

        /// <summary>
        /// Get available COM ports on the system
        /// </summary>
        public static string[] GetAvailablePorts()
        {
            return SerialPort.GetPortNames();
        }

        /// <summary>
        /// Send command to weighing scale (if supported)
        /// </summary>
        public void SendCommand(string command)
        {
            try
            {
                if (serialPort.IsOpen)
                {
                    serialPort.WriteLine(command);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending command: {ex.Message}");
            }
        }

        /// <summary>
        /// Request weight reading from scale (some scales support this)
        /// </summary>
        public void RequestWeight()
        {
            try
            {
                if (serialPort.IsOpen)
                {
                    // Common weight request commands for different scales
                    // Try sending a carriage return or specific command
                    serialPort.Write("\r");
                    // Some scales use: "W\r" or "P\r" or "S\r"
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error requesting weight: {ex.Message}");
            }
        }

        /// <summary>
        /// Simulate weight data for testing (when no scale is connected)
        /// </summary>
        public void SimulateWeightReading(double weight)
        {
            // Raise event with simulated weight
            WeightDataReceived?.Invoke(this, new WeightDataEventArgs 
            { 
                Weight = weight, 
                RawData = $"{weight:F2} kg\r\n" 
            });
        }

        /// <summary>
        /// Dispose resources
        /// </summary>
        public void Dispose()
        {
            ClosePort();
            serialPort?.Dispose();
        }
    }

    /// <summary>
    /// Event arguments for weight data received event
    /// </summary>
    public class WeightDataEventArgs : EventArgs
    {
        public double Weight { get; set; }
        public string RawData { get; set; }
    }
}
