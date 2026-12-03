
# IoTmate Device Simulator

Lekki symulator czujnika i listwy IoTmate dla Windows. Aplikacja służy do ręcznego i automatycznego testowania rejestracji urządzeń, połączenia MQTT oraz payloadów zgodnych z firmware’em ESP32-C3.

# Symulowanie urządzeń
- Aby poprawnie symulować działanie aplikacji powinniśmy otworzyć przynajmniej odwa okna symulatora, gdzie jedno okno udaje czujnik, a drugie listwę. Dzięki temu oba urządzenia są Online i możemy obserwować jak zmienia się ich stan.
1. Wypełniamy pola w sekcji "Konfiguracja połączenia"
2. Wpisujemy adres MAC, sekret sprzętowy i wybieramy typ urządzenia w sekcji "Parametry urządzenia i zapisane sesje"
3. Klikamy "Zarejestruj"
4. Klikamy "Połącz"
<img width="1074" height="875" alt="konfiguracja_czujnika_tutorial" src="https://github.com/user-attachments/assets/13f29336-8b7d-41e8-a907-994d8e256761" />

# Dane dla już dodanych urządzeń do pokoju:
- Czujnik: MAC i sekret: `AAAAAAAAAAAA`
- Listwa: MAC i sekret: `BBBBBBBBBBBB`

## Wymagania

- Windows 10 lub nowszy
- .NET 10 SDK
- Dostęp do backendu IoTmate i brokera MQTT

## Uruchomienie

Otwórz `IoTmate.DeviceSimulator.slnx` w Visual Studio albo uruchom projekt:

```powershell
dotnet run --project .\IoTmate.DeviceSimulator\IoTmate.DeviceSimulator.csproj
```

W sekcji połączenia ustaw adres backendu, host brokera, port i TLS. W środowisku deweloperskim można włączyć opcję ignorowania błędów certyfikatu. Nie należy używać jej w środowisku produkcyjnym.

## Typowy przebieg

1. Wybierz typ urządzenia, podaj MAC oraz sekret sprzętowy.
2. Zarejestruj urządzenie w backendzie. Otrzymany token jest używany jako hasło MQTT.
3. Wybierz wartości czujnika lub stan czterech gniazd.
4. Połącz się z brokerem. Dla czujnika zaznacz automatyczną publikację przed połączeniem albo włącz ją po połączeniu. Interwały można zmieniać w interfejsie.
5. Rozłącz urządzenie przyciskiem, aby opublikować status offline przed zamknięciem sesji.

Zapisane tokeny i sekrety sprzętowe są chronione przez Windows DPAPI dla bieżącego użytkownika.

## Protokół MQTT

Identyfikator klienta i nazwa użytkownika MQTT są równe znormalizowanemu MAC. Hasłem jest token zwrócony przez endpoint `POST /api/devices/register`.

| Urządzenie | Temat | Payload | Retained |
| --- | --- | --- | --- |
| Oba typy | `devices/{MAC}/status` | `{"online":true}` / `{"online":false}` | Tak |
| Czujnik | `devices/{MAC}/state` | `{"temperature":22.0,"humidity":45.0}` | Nie |
| Listwa | `devices/{MAC}/state` | `[true,false,true,false]` | Tak |
| Listwa — komendy | `devices/{MAC}/command` | `ON_1`…`ON_4` / `OFF_1`…`OFF_4` | Nie dotyczy |

Połączenie publikuje retained Last Will `{"online":false}` z QoS 1. Listwa subskrybuje komendy z QoS 1. Czujnik publikuje odczyty bez retained, zgodnie z firmware’em.
