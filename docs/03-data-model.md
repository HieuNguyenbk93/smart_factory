# Bảng entity

## Entity
1. Nhà máy - Sites
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 

2. Xưởng - Areas
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- SiteId: int, Foreign key (Sites-Id), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 

3. Dây chuyền - Lines
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- AreaId: int, Foreign key (Areas-Id), NOT NULL
- Status: tinyint, NOT NULL (0,1,2,3: Khởi tạo, sử dụng, bảo trì, khóa)
- RowVersion: rowversion, NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 

4. Trạm - Workstations
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL,
- LineId: int, Foreign key (Lines-Id), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 

5. Vật phẩm - Items
- Id: bigint, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- Type: tinyint, NOT NULL (0,1,2: Vật tư, Bán thành phẩm, Thành phẩm)
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 

6. Nhân viên - Users
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- SiteId: int, Foreign key (Sites-Id), NULL
- AreaId: int, Foreign key (Areas-Id), NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 

7. Quy trình - Workflows
- Id: int, NOT NULL, PRIMARY KEY
- Code: varchar(50), unique, NOT NULL
- Name: nvarchar(100), NOT NULL
- Status: tinyint, NOT NULL (0,1,2: Soạn thảo, Sử dụng, Khóa)
- LineId: int, Foreign key (Lines-Id), NOT NULL
- IsDelete: bit, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
- UpdatedBy: int, NULL
- UpdatedAt: datetime2, NULL 
> có filter unique ở 2 LineId với điều diện IsDelete = 0 and Status = 1

8. Quy trình chi tiết - WorkflowDetails
- Id: bigint, NOT NULL, PRIMARY KEY
- Description: nvarchar(500), NOT NULL
- WorkflowId: int, Foreign key (Workflows-Id), NOT NULL
- WorkstationId: int, Foreign key (Workstations-Id), NOT NULL
- OrderInLine: tinyint, NOT NULL
- CreatedBy: int, NOT NULL
- CreatedAt: datetime2, NOT NULL
> có unique index ở (WorkflowId, OrderInLine)

## Quan hệ
- 1 nhà máy có nhiều xưởng (1-n), 1 xưởng chỉ thuộc 1 nhà máy. Việc này đã được quy ước ở quy tắc nghiệp vụ. Trong thực tế cũng không có 1 xưởng thuộc nhiều nhà máy, trong 1 nhà máy có thể có nhiều xưởng
- 1 xưởng có nhiều dây chuyền (1-n), 1 dây chuyền chỉ thuộc 1 xưởng. Việc này đã được quy ước ở quy tắc nghiệp vụ. Trong thực tế 1 dây chuyền luôn được đặt cố định ở 1 xưởng.
- 1 dây chuyền có nhiều trạm (1-n), 1 trạm chỉ thuộc 1 dây chuyền. Việc này đã được quy ước ở quy tắc nghiệp vụ. Trong thực tế 1 dây chuyền sẽ có nhiều trạm để thực hiện các công việc trên dây chuyền
- 1 nhà máy có nhiều nhân viên (1-n), 1 nhân viên thuộc 0 hoặc 1 nhà máy, 0 đối với tài khoản admin, 1 đối với nhân viên, quản lý trong nhà máy
- 1 xưởng có nhiều nhân viên (1-n), 1 nhân viên thuộc 0 hoặc 1 xưởng. 0 với tài khoản admin, quản lý nhà máy; 1 với tài khoản nhân viên xưởng, quản lý xưởng
- 1 dây chuyền chỉ có 1 quy trình đang sử dụng. Việc thiết kế xóa mềm đã bỏ đi quan hệ 1-1 giữa 2 bảng Lines và Workflows Trong thực tế 1 dây chuyền chỉ làm theo 1 quy trình tại 1 thời điểm
- 1 quy trình gồm 1 hoặc nhiều chi tiết quy trình được đặt theo thứ tự sản xuất trên dây chuyền (1-n). Chi tiết quy trình chính là 1 trạm.

## ERD
```mermaid
erDiagram
  SITES ||..o{ AREAS : has
  SITES {
    int Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
  AREAS ||..o{ LINES : has
  AREAS {
    int Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    int SiteId FK
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
  LINES ||..o{ WORKSTATIONS : has
  LINES {
    int Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    int AreaId FK
    tinyint Status
    rowversion RowVersion
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
  WORKSTATIONS {
    int Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    int LineId FK
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
  WORKFLOWS ||..o{ WORKFLOWDETAILS : has
  WORKFLOWS }o..|| LINES : used
  WORKFLOWS {
    int Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    tinyint Status
    int LineId FK
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
  WORKSTATIONS ||..o{ WORKFLOWDETAILS : do
  WORKFLOWDETAILS {
    bigint Id PK
    nvarchar(500) Description
    int WorkflowId FK
    int WorkstationId FK
    tinyint OrderInLine
    int CreatedBy
    datetime2 CreatedAt
  }
  ITEMS {
    bigint Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    tinyint Type
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
  USERS }o..o| SITES : in
  USERS }o..o| AREAS : in
  USERS {
    int Id PK
    varchar(50) Code UK
    nvarchar(100) Name
    int? SiteId FK
    int? AreaId FK
    bit IsDelete
    int CreatedBy
    datetime2 CreatedAt
    int? UpdatedBy
    datetime2? UpdatedAt
  }
```
