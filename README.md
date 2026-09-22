# 🌿 Greenhouse Monitor

[🇬🇧 English](#english) | [🇬🇪 ქართული](#ქართული)

---

<a name="english"></a>

## 🇬🇧 English

### 📖 Description

**Greenhouse Monitor** is a smart greenhouse monitoring system. An **ESP32** microcontroller collects environmental data from various sensors and transmits it to a **C# WPF** desktop application via **WiFi** or **USB**.

The desktop application supports monitoring and managing multiple greenhouse devices simultaneously.

### 🛠️ Hardware & Sensors

The system uses an **ESP32** microcontroller connected to three main sensors:

* **DHT11** (`GPIO4`) — Measures ambient temperature and humidity.
* **Soil Sensor** (`GPIO32`) — Measures soil moisture.
* **LDR GL5528** (`GPIO34`) — Measures light intensity.

### 💻 Software Architecture

#### 🤖 ESP32 Firmware

* Written in **Arduino C++**.
* Uses **WiFiManager** for initial network configuration.
* Runs an **HTTP server on port 80**.
* Provides sensor telemetry through the `/data` endpoint.
* Sends sensor data over Serial USB every **2 seconds** at **115200 baud rate**.

#### 🖥️ C# WPF Desktop Application

* Built with **C# and .NET**.
* Provides user authentication and registration.
* Allows users to add and manage multiple ESP32 devices.
* Displays real-time greenhouse sensor data.
* Supports different connection modes.

### 🔌 Device Management

The C# application polls data every **2 seconds** from connected ESP32 devices.

Users can assign names to devices and select one of three connection modes:

1. **WiFi Mode** — Connects to the ESP32 using its IP address.
2. **USB Mode** — Connects through a COM port such as `COM3`.
3. **Simulation Mode** — Generates random sensor data for testing without a physical device.

### 📊 Plant Status & Thresholds

The system automatically determines the plant condition based on the received sensor values.

| Status        | Conditions                                                                    |
| :------------ | :---------------------------------------------------------------------------- |
| **❌ BAD**     | Soil < 1000, Temperature > 38°C or < 10°C, Air Humidity < 20%, or Light < 500 |
| **⚠️ NORMAL** | Soil < 2000, Temperature > 30°C, Air Humidity < 40%, or Light < 1500          |
| **✅ GOOD**    | All parameters are within the optimal range                                   |

### 📄 Sample ESP32 JSON Response

```json
{
  "temperature": 25.2,
  "humidity": 45.7,
  "soil": 656,
  "light": 3111,
  "status": "BAD"
}
```

---

<a name="ქართული"></a>

## 🇬🇪 ქართული

### 📖 აღწერა

**Greenhouse Monitor** არის ჭკვიანი სათბურის მონიტორინგის სისტემა. **ESP32** მიკროკონტროლერი სხვადასხვა სენსორის საშუალებით აგროვებს გარემოს მონაცემებს და **WiFi-ის** ან **USB-ის** საშუალებით გადასცემს **C# WPF** დესკტოპ აპლიკაციას.

დესკტოპ აპლიკაცია საშუალებას იძლევა ერთდროულად მოხდეს რამდენიმე სათბურის მოწყობილობის მონიტორინგი და მართვა.

### 🛠️ აპარატურა და სენსორები

სისტემა იყენებს **ESP32** მიკროკონტროლერს, რომელიც დაკავშირებულია სამ ძირითად სენსორთან:

* **DHT11** (`GPIO4`) — ზომავს გარემოს ტემპერატურასა და ტენიანობას.
* **ნიადაგის ტენიანობის სენსორი** (`GPIO32`) — ზომავს ნიადაგის ტენიანობას.
* **LDR GL5528** (`GPIO34`) — ზომავს განათების ინტენსივობას.

### 💻 პროგრამული არქიტექტურა

#### 🤖 ESP32 Firmware

* დაწერილია **Arduino C++**-ში.
* საწყისი ქსელური კონფიგურაციისთვის იყენებს **WiFiManager**-ს.
* ამუშავებს **HTTP სერვერს 80-ე პორტზე**.
* სენსორების მონაცემებს ხელმისაწვდომს ხდის `/data` endpoint-ის საშუალებით.
* USB Serial-ის საშუალებით აგზავნის სენსორების მონაცემებს ყოველ **2 წამში**, **115200 baud rate** სიჩქარით.

#### 🖥️ C# WPF დესკტოპ აპლიკაცია

* შექმნილია **C# და .NET** ტექნოლოგიების გამოყენებით.
* უზრუნველყოფს მომხმარებლის ავტორიზაციასა და რეგისტრაციას.
* მომხმარებელს შეუძლია რამდენიმე ESP32 მოწყობილობის დამატება და მართვა.
* აჩვენებს სათბურის სენსორების რეალურ დროში მიღებულ მონაცემებს.
* მხარდაჭერილია მოწყობილობასთან დაკავშირების რამდენიმე რეჟიმი.

### 🔌 მოწყობილობების მართვა

C# აპლიკაცია დაკავშირებული ESP32 მოწყობილობებიდან მონაცემებს ყოველ **2 წამში** იღებს.

მომხმარებელს შეუძლია მოწყობილობას მიანიჭოს სახელი და აირჩიოს დაკავშირების სამი რეჟიმიდან ერთ-ერთი:

1. **WiFi Mode** — ESP32-ს უკავშირდება მისი IP მისამართის გამოყენებით.
2. **USB Mode** — მოწყობილობას უკავშირდება COM პორტის საშუალებით, მაგალითად `COM3`.
3. **Simulation Mode** — ფიზიკური მოწყობილობის გარეშე ქმნის შემთხვევით სენსორულ მონაცემებს ტესტირებისთვის.

### 📊 მცენარის მდგომარეობა და ზღვრები

სისტემა მიღებული სენსორული მონაცემების საფუძველზე ავტომატურად განსაზღვრავს მცენარის მდგომარეობას.

| სტატუსი                   | პირობები                                                                             |
| :------------------------ | :----------------------------------------------------------------------------------- |
| **❌ BAD — ცუდი**          | Soil < 1000, ტემპერატურა > 38°C ან < 10°C, ჰაერის ტენიანობა < 20%, ან განათება < 500 |
| **⚠️ NORMAL — ნორმალური** | Soil < 2000, ტემპერატურა > 30°C, ჰაერის ტენიანობა < 40%, ან განათება < 1500          |
| **✅ GOOD — კარგი**        | ყველა პარამეტრი ოპტიმალურ დიაპაზონშია                                                |

### 📄 ESP32-ის JSON პასუხის მაგალითი

```json
{
  "temperature": 25.2,
  "humidity": 45.7,
  "soil": 656,
  "light": 3111,
  "status": "BAD"
}
```

---

### 🔗 ენის შეცვლა

README-ის ზედა ნაწილში მოცემულ ღილაკებზე დაჭერით შეგიძლია პირდაპირ გადახვიდე შესაბამის ენაზე:

**[🇬🇧 English](#english)** | **[🇬🇪 ქართული](#ქართული)**
