# RentACar mobilna

Flutter aplikacija za Android namijenjena korisnicima agencije. Obuhvata početni ekran s preporukama, pregled
vozila, rezervaciju s plaćanjem karticom, historiju rezervacija i plaćanja, recenzije, notifikacije i profil.

## Pokretanje iz izvornog koda

Potrebni su Flutter SDK i Android Studio s pokrenutim Android emulatorom. API mora biti pokrenut (upute su u
glavnom [README.md](../../README.md)).

```
cd UI/rentacar_mobile
flutter pub get
flutter run
```

Aplikacija se spaja na API na adresi `http://10.0.2.2:5001/`, koja u Android emulatoru označava računar na kojem
radi API. Druga adresa se zadaje pri pokretanju:

```
flutter run --dart-define=API_BASE_URL=http://adresa:port/
```

Prijava: korisničko ime `mobile`, lozinka `test`.
