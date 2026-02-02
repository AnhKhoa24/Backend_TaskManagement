# Hướng dẫn chạy project TaskManagement (.NET + PostgreSQL)

1. **Chưa có PostgreSQL** → dùng **Docker Compose** để tạo database
2. **Đã có PostgreSQL** → cấu hình lại **connection string** trong `appsettings.json`

---

## Yêu cầu môi trường

* .NET SDK **8.0**
* Docker & Docker Compose (nếu chưa có DB)
* PostgreSQL (nếu đã có DB sẵn)

---

## Trường hợp 1: CHƯA có PostgreSQL → dùng Docker Compose

### 1. Chạy PostgreSQL bằng Docker

Tại thư mục gốc project (nơi có `docker-compose.yml`):

```bash
docker compose up -d
```

Docker sẽ tạo:

* PostgreSQL container
* Database: `TaskManagement`
* Port: `5432`

Kiểm tra container:

```bash
docker ps
```

---

### Cấu hình `appsettings.json`

Cấu hình chuỗi kết nối:

```json
"ConnectionStrings": {
  "Database": "Host=localhost;Port=5432;Database=TaskManagement;Username=[your user name];Password=[your password]"
}
```

---

## Trường hợp 2: ĐÃ có PostgreSQL sẵn

### 1. Tạo database

```sql
CREATE DATABASE "TaskManagement";
```

---

### 2. Sửa `appsettings.json`

Mở file `appsettings.json` và thay connection string cho phù hợp:

```json
"ConnectionStrings": {
  "Database": "Host=YOUR_HOST;Port=5432;Database=TaskManagement;Username=YOUR_USERNAME;Password=YOUR_PASSWORD"
}
```

Cài đặt Cors:

```json
"Cors": {
      "AngularApp": ["http://localhost:4200"]
   }
```

Cập đường của ứng dụng font-end

## Chạy migration cập nhật database

### 1. Chạy migration cập nhật database

Tại thư mục gốc project:

```bash
dotnet ef database update
```

Lệnh này sẽ:

* Tạo bảng trong PostgreSQL
* Đồng bộ schema theo migration hiện có

---

## Chạy project

Tại thư mục gốc project:

```bash
dotnet run
```

## Truy cập API

Sau khi chạy thành công, API sẽ có dạng:

* [http://localhost:5045](http://localhost:5000/)

(Port có thể khác tuỳ cấu hình tại lauchSetting.json)
