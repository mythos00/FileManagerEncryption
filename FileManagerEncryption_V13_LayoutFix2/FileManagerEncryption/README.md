# Secure File Manager — V12

C# WinForms (.NET 8) + PostgreSQL + Npgsql layihəsi.

## Əsas funksiyalar
- Login və qeydiyyat; PBKDF2-SHA256 ilə parol yoxlanması.
- İstifadəçi üzrə fayl izolyasiyası.
- AES-256-GCM şifrələmə; şifrələnmiş məlumatın Base64 kimi PostgreSQL-də saxlanması.
- Drag & Drop və çoxsaylı fayl əlavə etmə.
- TXT yaratmaq, mətn faylını redaktə etmək, adını dəyişmək, yükləmək və xarici tətbiqdə preview açmaq.
- Lokal faylları `.enc` formatında şifrələmək və şifrəsini açmaq.
- Qovluq yaratmaq, faylları qovluqlara köçürmək və qovluq üzrə baxmaq.
- Fayl adı üzrə axtarış.
- Soft delete, zibil qutusu, bərpa və birdəfəlik silmə.
- Fayl redaktəsindən əvvəl əvvəlki versiyanın saxlanması və versiyanın bərpası.
- SHA-256 bütövlük yoxlaması.
- Dashboard statistikası.
- ZIP backup (fayllar şifrələnmiş Base64 məlumatı kimi ixrac olunur).
- ZIP sıxışdırma və çoxsaylı faylı ZIP arxivinə yükləmə.
- Parol dəyişmə zamanı mövcud faylların və versiyaların yeni açarla yenidən şifrələnməsi.
- Audit məlumatlarının PostgreSQL `audit_events` cədvəlinə və lokal `Logs/system-log.txt` faylına yazılması.
- Hesabdan çıxış və proqramdan çıxış.

## Visual Studio Designer
Bütün WinForms interfeysləri `*.Designer.cs` fayllarındadır. `MainForm.cs` hadisə məntiqini və servis çağırışlarını saxlayır. `MainForm.cs` üzərində sağ klik → **View Designer** ilə interfeysi dəyişmək olar. Yeni parol pəncərəsi də `PasswordChangeForm.Designer.cs` faylında dizayn edilir.

## Database və mövcud məlumatlar
1. PostgreSQL-də `file_manager_db` adlı database yaradın.
2. `appsettings.json` daxilində ConnectionString-i dəyişin.
3. `dotnet restore`, `dotnet build`, `dotnet run` icra edin.

`Database.Initialize()` yeni cədvəlləri və sütunları `CREATE TABLE IF NOT EXISTS` / `ALTER TABLE ... ADD COLUMN IF NOT EXISTS` ilə əlavə edir. Mövcud `app_users` və `stored_files` cədvəlləri silinmir. Yeniləmədən əvvəl database backup götürmək yenə də tövsiyə olunur.

## Vacib məhdudiyyətlər
- Preview Windows-un standart tətbiqi ilə açılır; proqram daxilində PDF/Office redaktoru deyil.
- ZIP backup ixrac üçündür; bu versiyada backup-ı avtomatik geri import edən funksiya yoxdur.
- SHA-256 sütunu köhnə fayllarda boşdursa, ilk yoxlama zamanı mövcud məzmun üçün ilkin hash yazılır; sonrakı yoxlamalar müqayisə edir.
- İki mərhələli autentifikasiya (2FA) və istifadəçilərarası şifrəli paylaşım bu versiyada daxil edilməyib. Bunlar açar mübadiləsi və əlavə hesab təhlükəsizliyi dizaynı tələb edir; işləməyən düymə kimi göstərilməyib.
- Böyük fayllar hazırda bütöv şəkildə RAM-a oxunur; çox böyük fayllar üçün stream əsaslı şifrələmə ayrıca optimallaşdırılmalıdır.

## Təhlükəsizlik qeydləri
- Base64 şifrələmə deyil; AES-GCM nəticəsinin kodlaşdırılmasıdır.
- Hesab parolu unudularsa, həmin paroldan törədilən açarla şifrələnmiş faylları açmaq mümkün olmaya bilər. Parol dəyişmə funksiyası mövcud faylları tranzaksiya daxilində yeni açarla yenidən şifrələyir.
- `appsettings.json` içindəki PostgreSQL parolunu real layihədə Windows Secret Store və ya mühit dəyişəni ilə saxlamaq daha təhlükəsizdir.
