# Bảng entity

## Entity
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
- Name: nvarchar(100), NOT NULL
- Description: nvarchar(500), NULL
- InputItemId: int, NULL
- OutputItemId: int, NULL
- IsActive: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

## Quan hệ
- 1 nhà máy có nhiều xưởng (1-n), 1 xưởng chỉ thuộc 1 nhà máy
- 1 xưởng có nhiều dây chuyền (1-n), 1 dây chuyền chỉ thược 1 xưởng
- 1 dây chuyền có nhiều trạm, 1 trạm chỉ được thuộc 1 dây chuyền. Bảng LineWorkstations có quan hệ n-n với bảng Lines, và n-n với bản Workstations. Quan hệ với bảng Items sẽ tùy trường hợp vì có thể không phải Trạm nào cũng có item input, output rõ ràng.
- 1 xưởng có nhiều nhân viên (1-n), 1 nhân viên chỉ thuộc 1 xưởng
