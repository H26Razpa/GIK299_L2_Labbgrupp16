# Reflektion – Labb 2, Labbgrupp 16

## Hur vi använde arrayen
Vi lagrade majs temperaturer i en int-array med 31 platser, där index 0 är
1 maj och index 30 är 31 maj. Arrayen ligger i klassen Temperaturanalys och
alla analyser (medel, median, max/min, sortering osv.) läser från den.
Det fungerade bra eftersom maj alltid har exakt 31 dagar.

## Om Disa vill analysera flera månader
Då blir arrayen ett problem. Vår konstruktor kräver exakt 31 värden och
kastar ett fel annars, så februari (28 dagar) eller juni (30 dagar) går inte
att analysera utan att ändra koden. Vi skulle kunna göra en array per månad,
men då behövs lika många variabler som månader och alla metoder måste köras
för varje array. En lång array för hela året fungerar också, men då måste vi
själva hålla reda på var varje månad börjar och slutar, och dagnumret blir
inte längre bara index + 1.

## Om Disa vill lägga till dagar i efterhand
En array har en fast storlek och kan inte växa. För att lägga till en dag
måste man skapa en ny, större array och kopiera över alla gamla värden.
Vi märkte detta själva: i Matcha och Typvärden skapar vi först en array med
31 platser och använder sedan Array.Resize för att få rätt storlek, och
Array.Resize skapar i praktiken en ny array och kopierar. Om dagar läggs
till ofta blir det mycket onödig kopiering.

## Begränsningar vi märkte i vår kod
- AntalDagar är en konstant (31), så programmet är byggt för just maj.
- I IQR-beräkningen använder vi index 7 och 23 för kvartilerna, vilket bara
  stämmer när det finns exakt 31 värden.
- Dagnumret räknas ut som index + 1, vilket bara fungerar för en månad.

## Vad vi skulle vilja ha istället
En datastruktur som kan växa och krympa medan programmet körs, så att vi
slipper skapa nya arrayer och kopiera. Det vore också bra om varje
temperatur kunde sparas tillsammans med sitt datum, så att vi inte behöver
räkna ut dagen från index och kan blanda olika månader.