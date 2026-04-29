# Okul Bilgi Sistemi

Bu proje .NET Framework 4.8, Entity Framework 6 ve MS SQL Server için hazırlanmıştır.

## Çözümler

- `OkulBilgiSistemi.Console.sln`: Öğrenci, bölüm ve fakülte listeleme console uygulaması.
- `OkulBilgiSistemi.Form.sln`: Fakülte ve bölüm ekleme Windows Forms uygulaması.
- `src\OkulBilgiSistemi.Data`: Veritabanı bağlantısı, EF Model First dosyaları, modeller ve servis katmanı.

## Veritabanı

İlk çalıştırmada `OkulBilgiSistemiModelFirst` veritabanı otomatik oluşturulur ve örnek kayıtlar eklenir. Varsayılan bağlantı `(localdb)\MSSQLLocalDB` kullanır. Farklı SQL Server kullanılacaksa iki uygulamadaki `App.config` içinde `OkulEntities` bağlantısı düzenlenebilir.

Model First dosyası `src\OkulBilgiSistemi.Data\ModelFirst\OkulModel.edmx` içindedir. Aynı modele ait `csdl`, `ssdl` ve `msl` dosyaları derleme çıktısına gömülür.

## Publish

`Yayinla.bat` çalıştırıldığında iki çözüm derlenir ve çıktılar ayrı ayrı oluşturulur:

- `publish\Console`
- `publish\WindowsForms`

SQL script ayrıca `Database\CreateDatabase.sql` dosyasındadır.
