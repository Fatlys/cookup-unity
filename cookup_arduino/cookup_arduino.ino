#include <Arduino.h>

// Encodeur
#include <M5_Encoder.h>
M5_Encoder monEncodeur;

// Communication OSC
#include <MicroOscSlip.h>
MicroOscSlip<128> monOsc(&Serial);

// Chronomètre
#include <Chrono.h>
Chrono chronoPot;

// Position de l'encodeur
int valeurEncodeur = 0;


// RÉCEPTION DES MESSAGES OSC
void traiterMessageOsc(MicroOscMessage &message)
{
    // DEL étape 1
    if (message.checkOscAddressAndTypeTags("/lumiere", "i"))
    {
        int valeur = message.nextAsInt();
        digitalWrite(3, valeur);
    }

    // DEL étape 2
    if (message.checkOscAddressAndTypeTags("/lumiere2", "i"))
    {
        int valeur = message.nextAsInt();
        digitalWrite(4, valeur);
    }

    // DEL étape 3
    if (message.checkOscAddressAndTypeTags("/lumiere3", "i"))
    {
        int valeur = message.nextAsInt();
        digitalWrite(5, valeur);
    }
}


void setup()
{
    // Communication série
    Serial.begin(115200);

    // Initialiser l'encodeur
    Wire.begin();
    monEncodeur.begin();

    // Configurer les trois DEL
    pinMode(3, OUTPUT);
    pinMode(4, OUTPUT);
    pinMode(5, OUTPUT);
}


void loop()
{
    // Recevoir les messages OSC
    monOsc.onOscMessageReceived(traiterMessageOsc);


    // ÉTAPE 2 : ENCODEUR

    // Mettre à jour l'encodeur
    monEncodeur.update();

    // Lire le changement de rotation
    int changementEncodeur = monEncodeur.getEncoderChange();

    if (changementEncodeur != 0)
    {
        // Additionner la rotation
        valeurEncodeur = valeurEncodeur + changementEncodeur;

        // Limiter entre 0 et 1023
        valeurEncodeur = constrain(valeurEncodeur, 0, 1023);
    }


    // Lecture toutes les 20 millisecondes
    if (chronoPot.hasPassed(20))
    {
        chronoPot.restart();


        // ÉTAPE 1 : POTENTIOMÈTRE

        // Lire le potentiomètre
        int valeur = analogRead(2);

        // Envoyer la température
        monOsc.sendInt("/tourner", valeur);


        // ÉTAPE 2 : ENCODEUR

        // Envoyer la position
        monOsc.sendInt("/enc/rot", valeurEncodeur);


        // ÉTAPE 3 : PHOTORÉSISTANCE

        // Lire la photorésistance
        int valeurPhoto = analogRead(1);

        // Envoyer la luminosité
        monOsc.sendInt("/photo", valeurPhoto);
    }
}