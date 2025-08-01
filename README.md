# # C# Weather Application

A desktop weather application built with C# Windows Forms that provides real-time weather information with dynamic backgrounds and weather icons.

## 🌤️ Features

- **Real-time Weather Data**: Get current weather conditions for any city worldwide
- **Dynamic Backgrounds**: Automatically changes background based on day/night cycle
- **Weather Icons**: Displays current weather condition icons from WeatherAPI
- **Comprehensive Weather Info**: Shows temperature, humidity, wind speed, and atmospheric pressure
- **Location Details**: Displays city and region information
- **Clean UI**: Modern Windows Forms interface with transparent elements

## 🚀 Tech Stack

- **Framework**: .NET Framework 4.7.2
- **UI**: Windows Forms
- **API**: WeatherAPI.com
- **JSON Processing**: Newtonsoft.Json
- **HTTP Client**: WebClient
- **Language**: C#

## 📁 Project Structure

```
weatherApp/
├── Form1.cs              # Main form logic and weather fetching
├── Form1.Designer.cs     # Windows Forms designer generated code
├── Program.cs            # Application entry point
├── WeatherInfo.cs        # Data models for API response
├── packages.config       # NuGet package configuration
└── Resources/            # Background images and icons
```

## 🛠️ Prerequisites

- **Visual Studio 2019** or later
- **.NET Framework 4.7.2** or higher
- **Internet connection** for API calls
- **WeatherAPI.com account** (free tier available)

## 📦 Dependencies

- **Newtonsoft.Json 13.0.3** - JSON serialization/deserialization
- **System.Windows.Forms** - UI framework
- **System.Net** - HTTP client functionality

## 🔧 Installation & Setup

### 1. Clone the Repository
```bash
git clone <repository-url>
cd weatherApp
```

### 2. Get WeatherAPI Key
1. Visit [WeatherAPI.com](https://www.weatherapi.com/)
2. Create a free account
3. Get your API key from the dashboard
4. Replace the API key in `Form1.cs`:
   ```csharp
   string APIKey = "YOUR_API_KEY_HERE";
   ```

### 3. Setup Background Images
1. Create two background images:
   - **Day background**: Save as `Untitled design (1).png`
   - **Night background**: Save as `Untitled design.png`
2. Update the file paths in `Form1.cs`:
   ```csharp
   // Update these paths to your image locations
   imagePath = @"C:\Path\To\Your\Day\Background.png";     // Day
   imagePath = @"C:\Path\To\Your\Night\Background.png";   // Night
   ```

### 4. Install NuGet Packages
```bash
# In Package Manager Console
Install-Package Newtonsoft.Json -Version 13.0.3
```

### 5. Build and Run
1. Open the solution in Visual Studio
2. Build the solution (Ctrl+Shift+B)
3. Run the application (F5)

## 🎮 Usage

### Getting Weather Information
1. **Enter City Name**: Type any city name in the text box
2. **Click Search**: Press the "Search" button to fetch weather data
3. **View Results**: Weather information will be displayed including:
   - Current weather condition
   - Temperature (°C)
   - Humidity percentage
   - Wind speed (km/h)
   - Atmospheric pressure (mb)
   - Location (region)
   - Weather icon

### Dynamic Features
- **Background Changes**: Automatically switches between day/night backgrounds
- **Weather Icons**: Downloads and displays current condition icons
- **Real-time Data**: Always shows the most current weather information

## 🌐 API Integration

### WeatherAPI.com Endpoints
The app uses the current weather endpoint:
```
https://api.weatherapi.com/v1/current.json?key={API_KEY}&q={CITY}&aqi=yes
```

### API Response Structure
```json
{
  "location": {
    "name": "City Name",
    "region": "Region",
    "country": "Country"
  },
  "current": {
    "temp_c": 25.0,
    "condition": {
      "text": "Sunny",
      "icon": "//cdn.weatherapi.com/weather/64x64/day/113.png"
    },
    "humidity": 60,
    "wind_kph": 15.0,
    "pressure_mb": 1013.0,
    "is_day": 1
  }
}
```
## 🔒 Security Considerations

⚠️ **Important Security Notes**:
- **API Key Exposure**: The API key is hardcoded in the source. For production:
  - Store in configuration files
  - Use environment variables
  - Implement secure key management
- **Input Validation**: Add validation for city name input
- **Error Handling**: Implement proper exception handling for network failures

### Creating Installer
1. Add Setup Project to solution
2. Include all dependencies
3. Package background images as resources
4. Create installation package

## 🛠️ Troubleshooting

### Common Issues

**API Key Not Working**
- Verify API key is correct and active
- Check WeatherAPI.com dashboard for usage limits
- Ensure internet connection is available

**Background Images Not Loading**
- Verify image file paths are correct
- Check file permissions
- Ensure image files exist at specified locations

**JSON Parsing Errors**
- Check API response format
- Verify Newtonsoft.Json package is installed
- Review WeatherInfo class structure

**Network Errors**
- Check internet connectivity
- Verify API endpoint URL
- Review firewall settings

## 🌟 Future Enhancements

- [ ] **5-Day Forecast**: Extended weather predictions
- [ ] **Multiple Locations**: Save and switch between favorite cities
- [ ] **Weather Alerts**: Severe weather notifications
- [ ] **Settings Panel**: Customize units (°F/°C, mph/kph)
- [ ] **Themes**: Multiple UI themes and color schemes
- [ ] **Offline Mode**: Cache recent weather data
- [ ] **System Tray**: Minimize to system tray with quick access
- [ ] **Weather Maps**: Integration with weather radar maps

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 🙏 Acknowledgments

- **WeatherAPI.com** for providing reliable weather data API
- **Newtonsoft.Json** for excellent JSON processing capabilities
- **Microsoft** for Windows Forms framework
- **Community** for continued support and feedback

## 📞 Support

For support, questions, or feature requests:
- Open an issue on GitHub
- Check the troubleshooting section
- Review WeatherAPI.com documentation

---

**Made with ❤️ using C# and Windows Forms**
