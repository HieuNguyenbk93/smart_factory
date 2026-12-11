# Bảng entity

## Entity
1. Nhà máy - Sites
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

2. Xưởng - Areas
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- SiteId: int, Foreign key (Sites-Id), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

3. Dây chuyền - Lines
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- AreaId: int, Foreign key (Areas-Id), NOT NULL
- Status: tinyint, NOT NULL (0,1,2,3: Khởi tạo, sử dụng, bảo trì, khóa)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

4. Trạm - Workstations
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL,
- LineId: int, Foreign key (Lines-Id), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

5. Vật phẩm - Items
- Id: bigint, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- Type: tinyint, NOT NULL (0,1,2: Vật tư, Bán thành phẩm, Thành phẩm)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

6. Nhân viên - Users
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- AreaId: int, Foreign key (Areas-Id)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NULL
- CreatedAt: datetime, NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime, NULL 

## Quan hệ
- 1 nhà máy có nhiều xưởng (1-n), 1 xưởng chỉ thuộc 1 nhà máy. Việc này đã được quy ước ở quy tắc nghiệp vụ. Trong thực tế cũng không có 1 xưởng thuộc nhiều nhà máy, trong 1 nhà máy có thể có nhiều xưởng
- 1 xưởng có nhiều dây chuyền (1-n), 1 dây chuyền chỉ thuộc 1 xưởng. Việc này đã được quy ước ở quy tắc nghiệp vụ. Trong thực tế 1 dây chuyền luôn được đặt cố định ở 1 xưởng.
- 1 dây chuyền có nhiều trạm (1-n), 1 trạm chỉ thuộc 1 dây chuyền. Việc này đã được quy ước ở quy tắc nghiệp vụ. Trong thực tế 1 dây chuyền sẽ có nhiều trạm để thực hiện các công việc trên dây chuyền
- 1 xưởng có nhiều nhân viên (1-n), 1 nhân viên chỉ thuộc 1 xưởng. Việc này đã được quy ước ở quy tắc nghiệp vụ.
Trong thực tế 1 nhân viên chỉ làm việc ở 1 xưởng.
