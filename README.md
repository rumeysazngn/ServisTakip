\# ServisTakip



ServisTakip, teknik servis süreçlerinin dijital ortamda yönetilmesi için geliştirilmiş web tabanlı bir servis takip ve otomasyon sistemidir.



\## Özellikler



\- Müşteri yönetimi

\- Cihaz, marka ve model yönetimi

\- Servis kaydı oluşturma ve takip etme

\- İş emri oluşturma ve teknisyene atama

\- Yedek parça ve stok yönetimi

\- Kritik stok takibi

\- Fatura oluşturma ve ödeme durumu takibi

\- Dosya ve görsel yükleme

\- Raporlama ekranı

\- Rol bazlı yetkilendirme

\- JWT tabanlı kimlik doğrulama

\- n8n ile otomatik email bildirimleri



\## Kullanılan Teknolojiler



\- ASP.NET Core MVC

\- ASP.NET Core Web API

\- SQL Server

\- Dapper

\- Bootstrap

\- JWT Authentication

\- n8n Automation



\## Proje Mimarisi



Proje katmanlı mimari yapısına göre geliştirilmiştir.



\- ServisTakip.Domain

\- ServisTakip.Application

\- ServisTakip.Infrastructure

\- ServisTakip.Api

\- ServisTakip.Web



\## Kullanıcı Rolleri



\- Admin

\- Servis Danışmanı

\- Teknisyen

\- Muhasebe



\## n8n Otomasyonları



Projede n8n kullanılarak iki otomasyon senaryosu hazırlanmıştır:



1\. Kritik stok seviyesine düşen parçalar için otomatik email bildirimi

2\. Servis durumu değiştiğinde müşteriye otomatik bilgilendirme emaili



\## Servis Durumları



\- Teknisyene Atandı

\- Devam Ediyor

\- Tamamlandı

\- Teslim Edildi



\## Amaç



Bu proje, teknik servis süreçlerinde müşteri, cihaz, servis, stok ve fatura yönetimini tek bir sistem üzerinden takip edilebilir hale getirmek amacıyla geliştirilmiştir.

