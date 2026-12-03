# RentACar desktop

Flutter aplikacija za Windows namijenjena administratoru agencije. Obuhvata Dashboard, vozila, dodatnu opremu,
servise, sezonske cijene, rezervacije, korisnike, recenzije, šifarnike i PDF izvještaje.

## Pokretanje iz izvornog koda

Potrebni su Flutter SDK i Visual Studio s opcijom „Desktop development with C++”. API mora biti pokrenut
(upute su u glavnom [README.md](../../README.md)).

```
cd UI/rentacar_desktop
flutter pub get
flutter run -d windows
```

Aplikacija se spaja na API na adresi `http://localhost:5001/`. Druga adresa se zadaje pri pokretanju:

```
flutter run -d windows --dart-define=API_BASE_URL=http://adresa:port/
```

Prijava: korisničko ime `desktop`, lozinka `test`.
