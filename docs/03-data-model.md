# Bảng entity

1. Nhà máy - Sites
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique
- Name: nvarchar(100), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

2. Xưởng - Areas
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique
- Name: nvarchar(100), NOT NULL
- SiteId: int, Foreign key (Sites-Id)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

3. Dây chuyền - Lines
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique
- Name: nvarchar(100), NOT NULL
- AreaId: int, Foreign key (Areas-Id)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

4. Trạm - Workstations
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique
- Name: nvarchar(100), NOT NULL
- Status: tinyint, NOT NULL (0,1,2,3: Khởi tạo, sử dụng, bảo trì, khóa)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

5. Vật phẩm - Items
- Id: longint, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique
- Name: nvarchar(100), NOT NULL
- Type: tinyint, NOT NULL (0,1,2: Vật tư, Bán thành phẩm, Thành phẩm)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

6. Nhân viên - Users
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique
- Name: nvarchar(100), NOT NULL
- AreaId: int, Foreign key (Areas-Id)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

7. Dây chuyền Trạm - LineWorkstations:
- Id: longint, NOT NULL, PRIMARY KEY
- LineId: int, NOT NULL
- WorkstationId: int, NOT NULL
- OrderLine: byte, NOT NULL
