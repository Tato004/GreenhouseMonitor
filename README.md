# 🌿 Greenhouse Monitor

[English](#english) | [ქართული](#ქართული)

---

<a name="english"></a>
## 🇬🇧 English

### Description
**Greenhouse Monitor** is a smart greenhouse monitoring system. An **ESP32** microcontroller collects environmental data from various sensors and transmits it to a **C# WPF** desktop application via **WiFi** or **USB**. The desktop app supports monitoring and managing multiple devices simultaneously.

### 🛠️ Hardware & Sensors
The system runs on an **ESP32** microcontroller connected to three main sensors:
* **DHT11** (on `GPIO4`) — Measures ambient temperature and humidity.
* **Soil Sensor** (on `GPIO32`) — Measures soil moisture.
* **LDR GL5528** (on `GPIO34`) — Measures light intensity.

### 💻 Software Architecture

#### 🤖 ESP32 (Firmware)
* Written in **Arduino C++**.
* Uses **WiFiManager** for initial network configuration.
* Runs an **HTTP server (Port 80)** serving telemetry data at the `/data` endpoint.
* Sends sensor data over Serial USB every 2 seconds at **115200 baud rate**.

#### 🖥️ C# WPF Desktop App
* Built on the **.NET** framework.
* **UI Structure:**
  * `MainWindow` & `SignUp` — Authentication and user registration.
  * `Dashboard` & `HomePage` — Navigation and device list management.
  * `DeviceCard` — Visual representation for each connected greenhouse.
* **Models:** Data logic is handled inside `Device.cs`.

### 🔌 Device Management
The C# application polls data every **2 seconds** from all connected ESP32 devices. Users can name devices and choose between three connection modes:
1. **WiFi Mode:** Connects using the device's IP address.
2. **USB Mode:** Connects via COM port (e.g., `COM3`).
3. **Simulation Mode:** Generates random test data for offline testing.

### 📊 Plant Status & Thresholds
The system automatically determines plant health based on received metrics:

| Status | Conditions |
| :--- | :--- |
| **❌ BAD** | Soil < 1000, Temp > 38°C or < 10°C, Air Humidity < 20%, or Light < 500. |
| **⚠️ NORMAL** | Soil < 2000, Temp > 30°C, Air Humidity < 40%, or Light < 1500. |
| **✅ GOOD** | All parameters are within optimal range. |

#### 📄 Sample ESP32 JSON Response:
```json
{
  "temperature": 25.2,
  "humidity": 45.7,
  "soil": 656,
  "light": 3111,
  "status": "BAD"
}
