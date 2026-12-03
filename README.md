# Kalenteri

C# ja Windows Forms Kalenteri sovellus. Voit lisätä kalenterin valitulle päivälle ja poistaa niitä listasta. Merkityt päivät näkyvät kalenterissa lihavoituna.

## Toiminnot

- Lisää muistutus valitulle päivälle
- Poista valittu muistutus
- Tallentaa muistutukset ja merkityt päivät
- Lataa tallennetut tiedot ohjelman käynnistyessä

## Käyttö
  
1. Valitse päivä kalenterista
2. Kirjoita muistutus
3. Paina **Save**
4. Poistaaksesi valitse muistutus listasta ja paina **Delete**

## Teknologiat

- C#
- Windows Forms
- Tiedostotallennus
## Vuokaavio
![Kalenterin vuokaavio](tehtava-kaavio.drawio.jpg)

## Koodin pääkohdat

- Tiedot tallennetaan tiedostoihin `merkinnat.txt` ja `paivat.txt`.
- Ohjelma lataa tallennetut tiedot käynnistyessä.
- `Save_Click` lisää muistutuksen ja lihavoi päivän.
- `Delete_Click` poistaa muistutuksen ja poistaa lihavoinnin, jos päivällä ei ole muita muistutuksia.

## Jatkokehitysideat

## Jatkokehitysideat
- Hälytykset ja kellonaika
- Haku ja päiväkohtainen suodatus
