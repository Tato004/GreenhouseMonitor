#include <DHT.h> // საჭიროა DHT sensor libraryს დაინსტალირება
#include <WiFi.h>
#include <WebServer.h>
#include <WiFiManager.h>// საჭიროა wifimanagerის გაინსტალირება ibrary managerდან

#define DHTPIN 4
#define DHTTYPE DHT11
#define SOIL_PIN 32
#define LDR_PIN 34
/*
DHT11 — VCC→3.3V, GND→GND, DATA→GPIO4
Soil sensor — VCC→3.3V, GND→GND, AOUT→GPIO32
LDR მოდული — VCC→3.3V, GND→GND, AOUT→GPIO34
*/    

DHT dht(DHTPIN, DHTTYPE);
WebServer server(80);

String getStatus(float temperature, float humidity, int soilValue, int lightValue) {
  if (soilValue < 1000 || temperature > 38 || temperature < 10 || humidity < 20 || lightValue < 500)
    return "BAD";
  else if (soilValue < 2000 || temperature > 30 || humidity < 40 || lightValue < 1500)
    return "NORMAL";
  else
    return "GOOD";
}

void handleData() {
  float temperature = dht.readTemperature();
  float humidity = dht.readHumidity();
  int soilValue = analogRead(SOIL_PIN);
  int lightValue = analogRead(LDR_PIN);

  String status = getStatus(temperature, humidity, soilValue, lightValue);

  String json = "{";
  json += "\"temperature\":" + String(temperature) + ",";
  json += "\"humidity\":" + String(humidity) + ",";
  json += "\"soil\":" + String(soilValue) + ",";
  json += "\"light\":" + String(lightValue) + ",";
  json += "\"status\":\"" + status + "\"";
  json += "}";

  server.send(200, "application/json", json);
}

void setup() {
  Serial.begin(115200);
  dht.begin();

  /*როგორ მუშაობს პირველად:
  ESP32 ჩაირთვება და შექმნის WiFi ქსელს სახელად Greenhouse-ESP32
  ტელეფონით ან კომპიუტერით უკავშირდები ამ ქსელს
  ავტომატურად გაიხსნება პორტალი (ან ბრაუზერში 192.168.4.1)
  შეჰყავხარ შენი WiFi სახელი და პაროლი
  ESP32 ინახავს და უკავშირდება — მეორედ ეს პროცესი აღარ სჭირდება*/

  WiFiManager wifiManager;
  wifiManager.autoConnect("Greenhouse-ESP32");

  Serial.println("\nIP: " + WiFi.localIP().toString());

  server.on("/data", handleData);
  server.begin();
}

void loop() {
  server.handleClient();

  float temperature = dht.readTemperature();
  float humidity = dht.readHumidity();
  int soilValue = analogRead(SOIL_PIN);
  int lightValue = analogRead(LDR_PIN);
  String status = getStatus(temperature, humidity, soilValue, lightValue);

  Serial.print("IP: "); Serial.println(WiFi.localIP().toString());
  Serial.print("Temperature: "); Serial.print(temperature); Serial.println(" C");
  Serial.print("Humidity: "); Serial.print(humidity); Serial.println(" %");
  Serial.print("Soil: "); Serial.println(soilValue);
  Serial.print("Light: "); Serial.println(lightValue);
  Serial.print("Plant Status: "); Serial.println(status);
  Serial.println("----------------");

  delay(2000);
}