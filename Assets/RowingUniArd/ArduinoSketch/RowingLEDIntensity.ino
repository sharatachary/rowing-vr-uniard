int ledPin = 9; // PWM Pin
int currentBrightness = 0;
int lastBrightness = 0;

void setup() {
  Serial.begin(9600);
  pinMode(ledPin, OUTPUT);
}

void loop() {
  if (Serial.available() > 0) {
    // Unity sends a value 0-255
    currentBrightness = Serial.parseInt();
    //if(currentBrightness > 0)
      lastBrightness = currentBrightness;
    //Serial.println(currentBrightness);
    //analogWrite(ledPin, currentBrightness);
  }

  //Serial.println(lastBrightness);
  analogWrite(ledPin, lastBrightness);
}