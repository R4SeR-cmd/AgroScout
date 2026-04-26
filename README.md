# AgroScout — Геосоціальна платформа агроскаутингу

Веб-застосунок (агро-соцмережа) для спільної роботи агрономів, скаутів та фермерів:
геотеговані фотозвіти з полів, real-time обговорення, краудсорсинговий датасет для
подальшого аналізу ШІ.

## Ролі

- **Scout** — створює фотозвіти з GPS та описом проблеми.
- **Expert (Агроном)** — коментує, підтверджує/спростовує діагнози (верифікація).
- **AI-Асистент** — мікросервіс (`AI.API`), що автоматично залишає перший коментар
  з попереднім діагнозом під кожним новим постом.

## Функціонал

| Модуль | Реалізація |
| --- | --- |
| Інтерактивна карта та Поля | React + Leaflet, полігони зберігаються у PostGIS |
| Geo-Feed (стрічка подій) | Бічна панель із картками звітів, пошуком та фільтрами |
| Real-time коментарі | SignalR-хаб `/hubs/post`, група `post-{id}` |
| Trust Score + Verified | 3 унікальні експерти → статус Verified, trust 0–100 % |
| Кластери та теплова карта | `leaflet.markercluster` + `leaflet.heat` |
| AI-асистент | Мікросервіс `AI.API` з евристичним діагнозом (фолбек у Post.API) |

## Стек

- **Backend:** .NET 8, ASP.NET Core, SignalR, Entity Framework Core
- **Auth:** Duende IdentityServer (JWT)
- **DB:** PostgreSQL 16 + PostGIS + NetTopologySuite
- **Frontend:** React 18 + TypeScript + Vite, Leaflet, react-leaflet, SignalR JS
- **Storage:** локальний volume `/uploads` (готово до заміни на S3 / MinIO)

## Мікросервіси

| Сервіс | Порт | Призначення |
| --- | --- | --- |
| `User.API` | 8080 | IdentityServer + реєстрація/логін, JWKS |
| `Post.API` | 8081 | Пости, коментарі, SignalR, upload |
| `Geo.API`  | 8082 | Поля (PostGIS), пости в межах поля |
| `AI.API`   | 8083 | AI-діагностика (евристика + чек-лист) |

## Запуск

```bash
# Docker (рекомендовано)
docker compose up --build

# Frontend
cd front
npm install
npm run dev     # http://localhost:5173
```

Vite-проксі автоматично перенаправляє `/user-api`, `/post-api`, `/geo-api`, `/ai-api`
на локальні контейнери.
