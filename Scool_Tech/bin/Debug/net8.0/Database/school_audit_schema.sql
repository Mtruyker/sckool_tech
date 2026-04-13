CREATE TABLE IF NOT EXISTS roles
(
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        VARCHAR(50)  NOT NULL UNIQUE,
    description VARCHAR(200) NOT NULL
);

CREATE TABLE IF NOT EXISTS employees
(
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    last_name   VARCHAR(100) NOT NULL,
    first_name  VARCHAR(100) NOT NULL,
    middle_name VARCHAR(100),
    position    VARCHAR(150) NOT NULL,
    phone       VARCHAR(30),
    email       VARCHAR(150),
    is_active   BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at  TIMESTAMP    NOT NULL DEFAULT NOW(),
    CONSTRAINT uq_employees_email UNIQUE (email)
);

CREATE TABLE IF NOT EXISTS users
(
    id            INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username      VARCHAR(50)  NOT NULL UNIQUE,
    password_hash VARCHAR(500) NOT NULL,
    role_id       INTEGER      NOT NULL,
    employee_id   INTEGER      NOT NULL,
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMP    NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles (id),
    CONSTRAINT fk_users_employee FOREIGN KEY (employee_id) REFERENCES employees (id),
    CONSTRAINT uq_users_employee UNIQUE (employee_id)
);

CREATE TABLE IF NOT EXISTS classrooms
(
    id                      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    room_number             VARCHAR(20)  NOT NULL UNIQUE,
    name                    VARCHAR(150) NOT NULL,
    room_type               VARCHAR(100) NOT NULL,
    capacity                INTEGER      NOT NULL CHECK (capacity > 0),
    responsible_employee_id INTEGER,
    is_available            BOOLEAN      NOT NULL DEFAULT TRUE,
    notes                   TEXT,
    created_at              TIMESTAMP    NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_classrooms_employee FOREIGN KEY (responsible_employee_id) REFERENCES employees (id)
);

CREATE TABLE IF NOT EXISTS equipment_categories
(
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS equipment_statuses
(
    id          INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name        VARCHAR(100) NOT NULL UNIQUE,
    description VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS equipment
(
    id                      INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name                    VARCHAR(150) NOT NULL,
    inventory_number        VARCHAR(50)  NOT NULL UNIQUE,
    category_id             INTEGER      NOT NULL,
    status_id               INTEGER      NOT NULL,
    classroom_id            INTEGER,
    responsible_employee_id INTEGER,
    receipt_date            DATE         NOT NULL,
    cost                    NUMERIC(12, 2),
    notes                   TEXT,
    created_at              TIMESTAMP    NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_equipment_category FOREIGN KEY (category_id) REFERENCES equipment_categories (id),
    CONSTRAINT fk_equipment_status FOREIGN KEY (status_id) REFERENCES equipment_statuses (id),
    CONSTRAINT fk_equipment_classroom FOREIGN KEY (classroom_id) REFERENCES classrooms (id) ON DELETE SET NULL,
    CONSTRAINT fk_equipment_employee FOREIGN KEY (responsible_employee_id) REFERENCES employees (id) ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS bookings
(
    id             INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    classroom_id   INTEGER      NOT NULL,
    user_id        INTEGER      NOT NULL,
    title          VARCHAR(200) NOT NULL,
    purpose        VARCHAR(500) NOT NULL,
    start_at       TIMESTAMP    NOT NULL,
    end_at         TIMESTAMP    NOT NULL,
    attendee_count INTEGER      NOT NULL CHECK (attendee_count > 0),
    status         VARCHAR(50)  NOT NULL DEFAULT 'Активно',
    created_at     TIMESTAMP    NOT NULL DEFAULT NOW(),
    CONSTRAINT fk_bookings_classroom FOREIGN KEY (classroom_id) REFERENCES classrooms (id) ON DELETE CASCADE,
    CONSTRAINT fk_bookings_user FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE CASCADE,
    CONSTRAINT chk_bookings_period CHECK (end_at > start_at)
);

CREATE INDEX IF NOT EXISTS ix_classrooms_room_type ON classrooms (room_type);
CREATE INDEX IF NOT EXISTS ix_equipment_category_id ON equipment (category_id);
CREATE INDEX IF NOT EXISTS ix_equipment_status_id ON equipment (status_id);
CREATE INDEX IF NOT EXISTS ix_equipment_classroom_id ON equipment (classroom_id);
CREATE INDEX IF NOT EXISTS ix_bookings_classroom_period ON bookings (classroom_id, start_at, end_at);
CREATE INDEX IF NOT EXISTS ix_bookings_start_at ON bookings (start_at);

INSERT INTO roles (name, description)
VALUES ('Администратор', 'Полный доступ к кабинетам, оборудованию и бронированиям'),
       ('Сотрудник', 'Просмотр данных и создание собственных бронирований')
ON CONFLICT (name) DO NOTHING;

INSERT INTO employees (last_name, first_name, middle_name, position, phone, email, is_active)
VALUES ('Иванова', 'Мария', 'Сергеевна', 'Заместитель директора', '+7-927-000-00-01', 'ivanova@school.local', TRUE),
       ('Петров', 'Алексей', 'Николаевич', 'Учитель информатики', '+7-927-000-00-02', 'petrov@school.local', TRUE),
       ('Сидорова', 'Елена', 'Викторовна', 'Заведующая кабинетом физики', '+7-927-000-00-03', 'sidorova@school.local', TRUE),
       ('Смирнова', 'Ольга', 'Павловна', 'Заместитель директора по УВР', '+7-927-000-00-04', 'smirnova@school.local', TRUE),
       ('Кузнецов', 'Илья', 'Андреевич', 'Системный администратор', '+7-927-000-00-05', 'kuznetsov@school.local', TRUE),
       ('Волкова', 'Наталья', 'Игоревна', 'Библиотекарь', '+7-927-000-00-06', 'volkova@school.local', TRUE),
       ('Орлов', 'Дмитрий', 'Сергеевич', 'Учитель физики', '+7-927-000-00-07', 'orlov@school.local', TRUE),
       ('Федорова', 'Анна', 'Павловна', 'Педагог-организатор', '+7-927-000-00-08', 'fedorova@school.local', TRUE),
       ('Никитина', 'Юлия', 'Александровна', 'Учитель химии', '+7-927-000-00-09', 'nikitina@school.local', TRUE),
       ('Павлова', 'Лидия', 'Викторовна', 'Лаборант', '+7-927-000-00-10', 'pavlova@school.local', FALSE)
ON CONFLICT (email) DO NOTHING;

INSERT INTO equipment_categories (name, description)
VALUES ('Компьютерная техника', 'Компьютеры, ноутбуки, принтеры и периферия'),
       ('Проекционное оборудование', 'Проекторы, панели и экраны'),
       ('Лабораторное оборудование', 'Наборы и приборы для учебных экспериментов'),
       ('Сетевое оборудование', 'Коммутаторы, маршрутизаторы и точки доступа'),
       ('Аудиооборудование', 'Акустические системы, микрофоны и микшеры')
ON CONFLICT (name) DO NOTHING;

INSERT INTO equipment_statuses (name, description)
VALUES ('Исправно', 'Оборудование готово к использованию'),
       ('Требует обслуживания', 'Нужно плановое обслуживание или настройка'),
       ('Неисправно', 'Использование запрещено до ремонта'),
       ('На хранении', 'Оборудование временно не используется и находится в резерве')
ON CONFLICT (name) DO NOTHING;

INSERT INTO classrooms (room_number, name, room_type, capacity, responsible_employee_id, is_available, notes)
SELECT seed.room_number,
       seed.name,
       seed.room_type,
       seed.capacity,
       e.id,
       seed.is_available,
       seed.notes
FROM (VALUES ('101', 'Кабинет информатики', 'Компьютерный класс', 15, 'petrov@school.local', TRUE, 'Оснащен рабочими местами для учеников и проектором'),
             ('102', 'Лаборатория робототехники', 'Компьютерный класс', 12, 'kuznetsov@school.local', TRUE, 'Используется для кружков по робототехнике и подготовки к соревнованиям'),
             ('115', 'Мастерская технологии', 'Учебная мастерская', 18, 'kuznetsov@school.local', FALSE, 'Ведется переоснащение рабочих мест, кабинет временно закрыт'),
             ('203', 'Кабинет химии', 'Предметный кабинет', 24, 'nikitina@school.local', TRUE, 'Есть вытяжной шкаф и демонстрационный стол'),
             ('204', 'Кабинет физики', 'Предметный кабинет', 24, 'orlov@school.local', TRUE, 'Есть лабораторные столы и комплект датчиков'),
             ('210', 'Библиотека', 'Библиотека', 30, 'volkova@school.local', TRUE, 'Используется для читательских встреч и тихой самостоятельной работы'),
             ('305', 'Актовый зал', 'Многофункциональный зал', 80, 'fedorova@school.local', TRUE, 'Подходит для мероприятий, лекций и школьных собраний'),
             ('401', 'Методический кабинет', 'Методический кабинет', 12, 'smirnova@school.local', TRUE, 'Проводятся совещания, консультации и работа с документацией')) AS seed(room_number, name, room_type, capacity, employee_email, is_available, notes)
JOIN employees e ON e.email = seed.employee_email
ON CONFLICT (room_number) DO NOTHING;

INSERT INTO users (username, password_hash, role_id, employee_id, is_active)
SELECT seed.username,
       seed.password_hash,
       r.id,
       e.id,
       seed.is_active
FROM (VALUES ('admin', 'PBKDF2$10000$WVdLuJ3Dl9EtLXKS+/ohFQ==$63t7QMH/eWftUtDDvPj7CQxWm7u+rDwOoQBHWYS0FJo=', 'Администратор', 'ivanova@school.local', TRUE),
             ('teacher', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'petrov@school.local', TRUE),
             ('scheduler', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'smirnova@school.local', TRUE),
             ('it', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'kuznetsov@school.local', TRUE),
             ('librarian', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'volkova@school.local', TRUE),
             ('physics', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'orlov@school.local', TRUE),
             ('organizer', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'fedorova@school.local', TRUE),
             ('chemist', 'PBKDF2$10000$amvV08e4xhj6YLnRAMSE+g==$1Vy9kx/Shh4K6w1kw3UXJLlNE+dVBWTHKa6WTBMU1F0=', 'Сотрудник', 'nikitina@school.local', TRUE)) AS seed(username, password_hash, role_name, employee_email, is_active)
JOIN roles r ON r.name = seed.role_name
JOIN employees e ON e.email = seed.employee_email
ON CONFLICT (username) DO UPDATE
    SET password_hash = EXCLUDED.password_hash,
        role_id = EXCLUDED.role_id,
        employee_id = EXCLUDED.employee_id,
        is_active = EXCLUDED.is_active;

INSERT INTO equipment (name, inventory_number, category_id, status_id, classroom_id, responsible_employee_id, receipt_date, cost, notes)
SELECT seed.name,
       seed.inventory_number,
       c.id,
       s.id,
       cl.id,
       e.id,
       seed.receipt_date,
       seed.cost,
       seed.notes
FROM (VALUES ('Учебный ноутбук Lenovo V15', 'INV-2026-001', 'Компьютерная техника', 'Исправно', '101', 'petrov@school.local', DATE '2024-09-01', 54000.00, 'Используется на уроках информатики и для практических работ'),
             ('Моноблок Acer Veriton', 'INV-2026-002', 'Компьютерная техника', 'Исправно', '101', 'petrov@school.local', DATE '2024-08-20', 68000.00, 'Установлен на учительском рабочем месте'),
             ('Проектор Epson EB-X49', 'INV-2026-003', 'Проекционное оборудование', 'Исправно', '101', 'kuznetsov@school.local', DATE '2023-12-10', 72000.00, 'Подключен к стационарному ПК кабинета'),
             ('Набор LEGO Spike Prime', 'INV-2026-004', 'Лабораторное оборудование', 'Исправно', '102', 'kuznetsov@school.local', DATE '2025-01-17', 48900.00, 'Используется на занятиях по робототехнике'),
             ('Коммутатор TP-Link TL-SG2428', 'INV-2026-005', 'Сетевое оборудование', 'Исправно', '102', 'kuznetsov@school.local', DATE '2025-01-14', 31000.00, 'Обеспечивает сеть для лаборатории робототехники'),
             ('Интерактивная панель Lumien', 'INV-2026-006', 'Проекционное оборудование', 'Требует обслуживания', '203', 'nikitina@school.local', DATE '2022-11-01', 145000.00, 'Нужно откалибровать сенсорную панель'),
             ('Комплект датчиков Vernier', 'INV-2026-007', 'Лабораторное оборудование', 'Исправно', '204', 'orlov@school.local', DATE '2024-10-05', 86500.00, 'Используется в лабораторных работах по физике'),
             ('Учебный осциллограф', 'INV-2026-008', 'Лабораторное оборудование', 'Требует обслуживания', '204', 'orlov@school.local', DATE '2021-09-15', 39000.00, 'Требуется замена щупов и проверка калибровки'),
             ('Акустическая система Yamaha', 'INV-2026-009', 'Аудиооборудование', 'Исправно', '305', 'fedorova@school.local', DATE '2023-08-28', 119000.00, 'Используется для линеек, концертов и собраний'),
             ('Радиомикрофон Shure', 'INV-2026-010', 'Аудиооборудование', 'На хранении', '305', 'fedorova@school.local', DATE '2023-08-28', 27500.00, 'Резервный комплект для проведения мероприятий'),
             ('Сканер штрихкодов фонда', 'INV-2026-011', 'Компьютерная техника', 'Исправно', '210', 'volkova@school.local', DATE '2024-02-12', 15600.00, 'Используется для инвентаризации библиотечного фонда'),
             ('Принтер HP LaserJet', 'INV-2026-012', 'Компьютерная техника', 'Неисправно', '401', 'smirnova@school.local', DATE '2020-09-01', 22800.00, 'Требуется замена блока подачи бумаги'),
             ('Ноутбук для выездных мероприятий', 'INV-2026-013', 'Компьютерная техника', 'На хранении', NULL, 'fedorova@school.local', DATE '2024-11-11', 61200.00, 'Выдается для проведения конкурсов, олимпиад и мероприятий вне кабинетов')) AS seed(name, inventory_number, category_name, status_name, room_number, employee_email, receipt_date, cost, notes)
JOIN equipment_categories c ON c.name = seed.category_name
JOIN equipment_statuses s ON s.name = seed.status_name
LEFT JOIN classrooms cl ON cl.room_number = seed.room_number
LEFT JOIN employees e ON e.email = seed.employee_email
WHERE NOT EXISTS (
    SELECT 1
    FROM equipment existing
    WHERE existing.inventory_number = seed.inventory_number
);

INSERT INTO bookings (classroom_id, user_id, title, purpose, start_at, end_at, attendee_count, status)
SELECT cl.id,
       u.id,
       seed.title,
       seed.purpose,
       ((seed.local_start_at AT TIME ZONE 'Europe/Saratov') AT TIME ZONE 'UTC'),
       ((seed.local_end_at AT TIME ZONE 'Europe/Saratov') AT TIME ZONE 'UTC'),
       seed.attendee_count,
       seed.status
FROM (VALUES ('Урок информатики 8А', 'Плановый урок по теме алгоритмов и исполнителей', '101', 'teacher', CURRENT_DATE::timestamp + INTERVAL '9 hours', CURRENT_DATE::timestamp + INTERVAL '9 hours 45 minutes', 15, 'Активно'),
             ('Практикум по Python 10Б', 'Закрепление темы обработки данных и работы со строками', '101', 'teacher', CURRENT_DATE::timestamp + INTERVAL '10 hours', CURRENT_DATE::timestamp + INTERVAL '10 hours 45 minutes', 12, 'Активно'),
             ('Лабораторная работа 9Б', 'Изучение законов Ньютона с использованием датчиков движения', '204', 'physics', CURRENT_DATE::timestamp + INTERVAL '11 hours', CURRENT_DATE::timestamp + INTERVAL '11 hours 45 minutes', 18, 'Активно'),
             ('Библиотечный урок 6А', 'Работа с каталогом и электронным фондом библиотеки', '210', 'librarian', CURRENT_DATE::timestamp + INTERVAL '12 hours', CURRENT_DATE::timestamp + INTERVAL '12 hours 40 minutes', 20, 'Активно'),
             ('Совещание классных руководителей', 'Обсуждение плана воспитательной работы на четверть', '401', 'scheduler', CURRENT_DATE::timestamp + INTERVAL '1 day 9 hours', CURRENT_DATE::timestamp + INTERVAL '1 day 10 hours 30 minutes', 10, 'Активно'),
             ('Открытый урок по химии', 'Демонстрационный урок для молодых специалистов', '203', 'chemist', CURRENT_DATE::timestamp + INTERVAL '1 day 8 hours 30 minutes', CURRENT_DATE::timestamp + INTERVAL '1 day 9 hours 15 minutes', 22, 'Активно'),
             ('Педагогический совет', 'Подведение итогов четверти и подготовка к родительским собраниям', '305', 'organizer', CURRENT_DATE::timestamp + INTERVAL '1 day 14 hours', CURRENT_DATE::timestamp + INTERVAL '1 day 15 hours 30 minutes', 45, 'Активно'),
             ('Кружок робототехники', 'Практическая сборка и программирование автономных моделей', '102', 'it', CURRENT_DATE::timestamp + INTERVAL '2 days 15 hours', CURRENT_DATE::timestamp + INTERVAL '2 days 16 hours 30 minutes', 10, 'Активно')) AS seed(title, purpose, room_number, username, local_start_at, local_end_at, attendee_count, status)
JOIN classrooms cl ON cl.room_number = seed.room_number
JOIN users u ON u.username = seed.username
WHERE NOT EXISTS (
    SELECT 1
    FROM bookings existing
    WHERE existing.title = seed.title
      AND existing.start_at = ((seed.local_start_at AT TIME ZONE 'Europe/Saratov') AT TIME ZONE 'UTC')
);
