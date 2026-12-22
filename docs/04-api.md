# Tài liệu API

## 1. Quy tắc chung

### 1.1. Mã thành công

| Business Code | Ý nghĩa | HTTP Status |
| --- | --- | --- |
| SUCCESS | Thành công chung | 200 |
| CREATED | Tạo mới thành công | 201 |
| UPDATED | Cập nhật thành công | 200 |
| DELETED | Xóa thành công | 200 |
| NO_CONTENT | Thành công, không có dữ liệu trả về | 204 |

### 1.2. Mã thất bại

1. Nhóm lỗi Request / Validation
| Business Code | Ý nghĩa | HTTP Status |
| --- | --- | --- |
| INVALID_REQUEST | Request không hợp lệ | 400 |
| VALIDATION_ERROR | Dữ liệu không vượt qua validation | 400 |
| MISSING_REQUIRED_FIELD | Thiếu trường bắt buộc | 400 |
| INVALID_FIELD_FORMAT | Sai định dạng trường dữ liệu | 400 |

2. Nhóm lỗi dữ liệu
| Business Code | Ý nghĩa | HTTP Status |
| --- | --- | --- |
| ..._FORBIDDEN | Nằm ngoài phạm vi dữ liệu được truy cập | 403 |
| ..._NOT_FOUND | Không tìm thấy resource | 404 |
| ..._CODE_EXISTS | Mã đã tồn tại | 409 |
| ..._HAS_DEPENDENCIES | Resource đang có dữ liệu liên quan không thể xóa | 409 |
| ..._PRECONDITION_FAILED | Dữ liệu trước khi sửa đã được chỉnh sửa | 412 |

3. Nhóm lỗi hệ thống
| Business Code | Ý nghĩa | HTTP Status |
| --- | --- | --- |
| INTERNAL_SERVER_ERROR | Lỗi hệ thống | 500 |
| DATABASE_ERROR | Lỗi cơ sở dữ liệu | 500 |
| SERVICE_UNAVAILABLE | Dịch vụ không khả dụng | 503 |

### 1.3. Cấu trúc json
```
{
  "success": true,
  "code": "SUCCESS",
  "message": "Operation completed successfully",
  "data": {},
  "errors": null,
  "timestamp": "2026-12-15T10:30:00Z"
}
```
| Field | Kiểu dữ liệu | Mô tả |
| --- | --- | --- |
| success | boolean | Thành công hay thất bại |
| code | string | Business Code, thống nhất với FE để hiện thị thông báo tiếng việt |
| message | string | Thông báo của BE, thường là tiếng anh |
| data | object/array/null | Dữ liệu trả về |
| errors | array/null | Chi tiết lỗi, 1 mã lỗi có thể chứa nhiều lỗi khác nhau |
| timestamp | datetime | Thời gian phản hồi giờ UTC chuẩn |

Tôi không sử dụng Problem Details vì 1 vài trường như type, instance tôi thấy không cần thiết trong bài toán này. Mọi response, kể cả lỗi, đều dùng chung envelope ở trên, đồng thời HTTP status phản ánh đúng loại kết quả (xem bảng mục 1.1, 1.2). Chi tiết ở Quyết định 12.

- BE: lỗi nghiệp vụ được throw dưới dạng `BusinessException(code, status, message)`. Exception handler toàn cục bắt lại, đặt HTTP status tương ứng và trả envelope `success = false`. Lỗi validation của model binding được cấu hình qua `InvalidModelStateResponseFactory` để trả envelope với status 400. Lỗi không lường trước trả 500 với `code = INTERNAL_SERVER_ERROR`, không lộ chi tiết lỗi ra ngoài.
- FE: không cần try catch cho lỗi nghiệp vụ. HTTP client cấu hình một interceptor dùng chung, không throw theo HTTP status, chuẩn hóa mọi kết quả (kể cả response không phải envelope như lỗi gateway, mất mạng) về envelope. Màn hình chỉ cần kiểm tra `success` và hiển thị thông báo theo `code`.
- Trường `success` giúp FE phân biệt nhanh kết quả mà không cần đọc HTTP status; HTTP status giúp hạ tầng (log, giám sát, cache, proxy) hiểu đúng kết quả mà không cần đọc body.

### 1.4. Cấu trúc api
- Sử dụng route lồng cho api thêm do nó thể hiện được quan hệ cha - con chặt chẽ
- Sử dụng route phẳng cho sửa, xóa dữ liệu thể hiện tác động đến đúng dữ liệu đang cần sửa, xóa và do có Id của đối tượng rồi thì cũng sẽ tìm được Id cha không giống như thêm mới
- Sử dụng route phẳng cho api xem danh sách để dễ dàng kết hợp các điều kiện trong query mà không cần có 1 api mới
- Kiểm soát sửa đồng thời bằng trường `rowVersion`: BE trả `rowVersion` trong `data` của các API xem, tạo, sửa; FE gửi lại `rowVersion` trong body của các API sửa và chuyển trạng thái. Nếu `rowVersion` không khớp với dữ liệu hiện tại, BE trả mã `..._PRECONDITION_FAILED`, FE cần tải lại dữ liệu mới nhất
- Mọi response của API (cả thành công lẫn lỗi) đều trả header `Cache-Control: no-store`, cấu hình chung bằng middleware ở BE. Lý do: theo HTTP caching (RFC 9111), các status như 200, 404 được phép cache theo heuristic khi response không có header cache, nên proxy hoặc trình duyệt có thể trả lại kết quả cũ. Ví dụ GET /api/lines/999 trả 404, sau đó line 999 được tạo nhưng người khác vẫn nhận 404 từ cache. Dữ liệu của hệ thống thay đổi thường xuyên (trạng thái, `rowVersion`) và phụ thuộc quyền người gọi (403) nên không được cache ở bất kỳ tầng nào

## 2. Resource

### Nhà máy - Sites

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới nhà máy | /api/sites | POST | Admin | FR1 | CREATED | SITE_CODE_EXISTS |
| 2 | Sửa nhà máy | /api/sites/{siteId} | PATCH | Admin | FR1 | UPDATED | SITE_NOT_FOUND, SITE_CODE_EXISTS |
| 3 | Xóa nhà máy | /api/sites/{siteId} | DELETE | Admin | FR1, BR9 | DELETED | SITE_NOT_FOUND, SITE_HAS_DEPENDENCIES |
| 4 | Xem danh sách nhà máy | /api/sites?pageIndex=1&pageSize=10&keyword=word | GET | Admin | FR1 | SUCCESS | |
| 5 | Xem chi tiết thông tin nhà máy | /api/sites/{siteId} | GET | Admin | FR1 | SUCCESS | SITE_NOT_FOUND |

### Xưởng - Areas

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới xưởng | /api/sites/{siteId}/areas | POST | Admin, Quản lý nhà máy | FR2, BR1 | CREATED | AREA_CODE_EXISTS, SITE_NOT_FOUND, SITE_FORBIDDEN |
| 2 | Sửa xưởng | /api/areas/{areaId} | PATCH | Admin, Quản lý nhà máy | FR2, BR1, BR6 | UPDATED | AREA_NOT_FOUND, AREA_CODE_EXISTS, AREA_FORBIDDEN |
| 3 | Xóa xưởng | /api/areas/{areaId} | DELETE | Admin, Quản lý nhà máy | FR2, BR1, BR9 | DELETED | AREA_NOT_FOUND, AREA_HAS_DEPENDENCIES, AREA_FORBIDDEN |
| 4 | Xem danh sách xưởng | /api/areas?siteId=1&pageIndex=1&pageSize=10&keyword=word | GET | Admin, Quản lý nhà máy | FR2, FR9, FR10, BR1 | SUCCESS | SITE_NOT_FOUND, AREA_FORBIDDEN |
| 5 | Xem chi tiết thông tin xưởng | /api/areas/{areaId} | GET | Admin, Quản lý nhà máy | FR2, BR1 | SUCCESS | AREA_NOT_FOUND, AREA_FORBIDDEN |

### Dây chuyền - Lines

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới dây chuyền | /api/areas/{areaId}/lines | POST | Admin, Quản lý nhà máy | FR3, BR2 | CREATED | LINE_CODE_EXISTS, LINE_FORBIDDEN, AREA_NOT_FOUND, AREA_FORBIDDEN |
| 2 | Sửa dây chuyền | /api/lines/{lineId} | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng | FR3, BR2, BR7 | UPDATED | LINE_CODE_EXISTS, LINE_NOT_FOUND, LINE_FORBIDDEN, LINE_PRECONDITION_FAILED |
| 3 | Xóa dây chuyền | /api/lines/{lineId} | DELETE | Admin, Quản lý nhà máy, Quản lý xưởng | FR3, BR2, BR9 | DELETED |LINE_NOT_FOUND, LINE_HAS_DEPENDENCIES, LINE_FORBIDDEN |
| 4 | Xem danh sách dây chuyền | /api/lines?areaId=1&pageIndex=1&pageSize=10&keyword=word | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR3, FR8, BR2 | SUCCESS | AREA_NOT_FOUND, AREA_FORBIDDEN |
| 5 | Xem chi tiết thông tin dây chuyền | /api/lines/{lineId} | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR3, BR2 | SUCCESS | LINE_NOT_FOUND, LINE_FORBIDDEN |
| 6 | Chuyển trạng thái dây chuyền sang hoạt động | /api/lines/{lineId}/active | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | | UPDATED | LINE_NOT_FOUND, LINE_FORBIDDEN, LINES_INVALID_STATUS, LINES_HAS_NO_WORKFLOWS, LINE_PRECONDITION_FAILED |
| 7 | Chuyển trạng thái dây chuyền sang bảo trì | /api/lines/{lineId}/maintenance | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | | UPDATED | LINE_NOT_FOUND, LINE_FORBIDDEN, LINES_INVALID_STATUS, LINE_PRECONDITION_FAILED |
| 8 | Chuyển trạng thái dây chuyền sang khoá | /api/lines/{lineId}/disabled | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | | UPDATED | LINE_NOT_FOUND, LINE_FORBIDDEN, LINES_INVALID_STATUS, LINE_PRECONDITION_FAILED |

- Nhóm lỗi dữ liệu

| Business Code | Ý nghĩa | HTTP Status |
| --- | --- | --- |
| LINES_INVALID_STATUS | Dây chuyền ở trạng thái không hợp lệ để chuyển trạng thái | 409 |
| LINES_HAS_NO_WORKFLOWS | Dây chuyền chưa thiết lập quy trình để hoạt động | 409 |

### Trạm - Workstations

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới trạm | /api/lines/{lineId}/workstations | POST | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR4, BR4 | CREATED | WORKSTATION_CODE_EXISTS, LINE_NOT_FOUND, LINE_FORBIDDEN |
| 2 | Sửa trạm | /api/workstations/{workstationId} | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR4, BR4, BR8 | UPDATED | WORKSTATION_CODE_EXISTS, WORKSTATION_NOT_FOUND, WORKSTATION_FORBIDDEN |
| 3 | Xóa trạm | /api/workstations/{workstationId} | DELETE | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR4, BR4, BR9 | DELETED | WORKSTATION_NOT_FOUND, WORKSTATION_HAS_DEPENDENCIES, WORKSTATION_FORBIDDEN |
| 4 | Xem danh sách trạm | /api/workstations?lineId=1&pageIndex=1&pageSize=10&keyword=word | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR4, BR4 | SUCCESS | LINE_NOT_FOUND, LINE_FORBIDDEN |
| 5 | Xem chi tiết thông tin trạm | /api/workstations/{workstationId} | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR4, BR4 | SUCCESS | WORKSTATION_NOT_FOUND, WORKSTATION_FORBIDDEN |

### Vật phẩm - Items

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới vật phẩm | /api/items | POST | Admin, Quản lý nhà máy | FR6, BR5 | CREATED | ITEM_CODE_EXISTS |
| 2 | Sửa vật phẩm | /api/items/{itemId} | PATCH | Admin, Quản lý nhà máy | FR6, BR5 | UPDATED | ITEM_CODE_EXISTS, ITEM_NOT_FOUND |
| 3 | Xóa vật phẩm | /api/items/{itemId} | DELETE | Admin, Quản lý nhà máy | FR6, BR5 | DELETED | ITEM_NOT_FOUND, ITEM_HAS_DEPENDENCIES |
| 4 | Xem danh sách vật phẩm | /api/items?pageIndex=1&pageSize=10&keyword=word | GET | Mọi actor | FR6, FR7, BR5 | SUCCESS | |
| 5 | Xem chi tiết thông tin vật phẩm | /api/items/{itemId} | GET | Mọi actor | FR6, FR7, BR5 | SUCCESS | ITEM_NOT_FOUND |

### Nhân viên - Users

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới nhân viên | /api/users | POST | Admin, Quản lý nhà máy | FR5 | CREATED | USER_CODE_EXISTS, SITE_FORBIDDEN, AREA_FORBIDDEN |
| 2 | Sửa nhân viên | /api/users/{userId} | PATCH | Admin, Quản lý nhà máy | FR5 | UPDATED | USER_CODE_EXISTS, USER_NOT_FOUND, USER_FORBIDDEN |
| 3 | Xóa nhân viên | /api/users/{userId} | DELETE | Admin, Quản lý nhà máy | FR5 | DELETED | USER_NOT_FOUND, USER_FORBIDDEN |
| 4 | Xem danh sách nhân viên | /api/users?siteId=1&areaId=1&pageIndex=1&pageSize=10&keyword=word | GET | Admin, Quản lý nhà máy | FR5 | SUCCESS | SITE_FORBIDDEN, AREA_FORBIDDEN |
| 5 | Xem chi tiết thông tin nhân viên | /api/users/{userId} | GET | Admin, Quản lý nhà máy | FR5 | SUCCESS | USER_FORBIDDEN |

### Quy trình - Workflows

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới quy trình | /api/lines/{lineId}/workflows | POST | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11, BR3 | CREATED | WORKFLOW_CODE_EXISTS, LINE_NOT_FOUND, LINE_FORBIDDEN |
| 2 | Sửa quy trình chỉ sửa quy trình soạn thảo | /api/workflows/{workflowId} | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11, BR10 | UPDATED | WORKFLOW_CODE_EXISTS, WORKFLOW_NOT_FOUND, WORKFLOW_FORBIDDEN, WORKFLOW_INVALID_STATUS |
| 3 | Xóa quy trình | /api/workflows/{workflowId} | DELETE | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | DELETED | WORKFLOW_NOT_FOUND, WORKFLOW_FORBIDDEN, WORKFLOW_HAS_DEPENDENCIES, WORKFLOW_USED_IN_LINE |
| 4 | Xem danh sách quy trình | /api/workflows?lineId=1&pageIndex=1&pageSize=10&keyword=word | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | SUCCESS | LINE_NOT_FOUND, LINE_FORBIDDEN |
| 5 | Xem chi tiết thông tin quy trình | /api/workflows/{workflowId} | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | SUCCESS | WORKFLOW_FORBIDDEN |
| 6 | Chuyển trạng thái quy trình (chỉ chuyền xuôi) | /api/workflows/{workflowId}/next | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | | SUCCESS | WORKFLOW_INVALID_STATUS, WORKFLOW_HAS_NO_DETAILS, WORKFLOW_FORBIDDEN, WORKFLOW_USED_IN_LINE |
| 7 | Mở khóa quy trình đã khóa | /api/workflows/{workflowId}/active | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | | SUCCESS | WORKFLOW_INVALID_STATUS, WORKFLOW_FORBIDDEN, WORKFLOW_USED_IN_LINE |

- WORKFLOW_USED_IN_LINE dùng chung cho việc báo dây chuyền đang hoạt động không thể xóa hoặc chuyển trạng thái khóa của quy trình và việc mở khóa 1 quy trình ở 1 dây chuyền đang có quy trình khác hoạt động.

### Quy trình chi tiết - WorkflowDetails

| STT | Mô tả | Route | Method | Actor được gọi | FR/BR liên quan | Mã thành công | Mã thất bại |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 1 | Tạo mới chi tiết quy trình | /api/workflows/{workflowId}/workflowDetails | POST | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11, BR10 | CREATED | WORKFLOW_FORBIDDEN, WORKFLOW_NOT_FOUND, WORKFLOWDETAILS_ORDER_EXISTS |
| 2 | Sửa chi tiết quy trình cho LINE đang soạn thảo | /api/workflowDetails/{workflowDetailId} | PATCH | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | UPDATED | WORKFLOW_INVALID_STATUS, WORKFLOW_FORBIDDEN, WORKFLOW_NOT_FOUND, WORKFLOWDETAILS_ORDER_EXISTS |
| 3 | Xóa chi tiết quy trình cho LINE đang soạn thảo | /api/workflowDetails/{workflowDetailId} | DELETE | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | DELETED | WORKFLOW_INVALID_STATUS, WORKFLOW_FORBIDDEN, WORKFLOWDETAILS_NOT_FOUND |
| 4 | Xem danh sách chi tiết quy trình | /api/workflowDetails?workflowId=1&pageIndex=1&pageSize=10&keyword=word | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | SUCCESS | WORKFLOW_NOT_FOUND, WORKFLOW_FORBIDDEN |
| 5 | Xem chi tiết thông tin chi tiết quy trình | /api/workflowDetails/{workflowDetailId} | GET | Admin, Quản lý nhà máy, Quản lý xưởng, Quản lý dây chuyền | FR11 | SUCCESS | WORKFLOWDETAILS_NOT_FOUND |

- Nhóm lỗi dữ liệu

| Business Code | Ý nghĩa | HTTP Status |
| --- | --- | --- |
| WORKFLOWDETAILS_ORDER_EXISTS | Thứ tự (OrderInLine) đã tồn tại trong quy trình. BE bắt lỗi trùng unique index (WorkflowId, OrderInLine) từ DB (SQL Server 2601/2627) để trả mã này, kể cả khi 2 request đến gần như cùng lúc | 409 |

## 3. Mẫu chi tiết cho Dây chuyền

### 3.1. Tạo mới dây chuyền
- Request
```
</> HTTP
POST /api/areas/1/lines
Content-Type: application/json
```

```
</> JSON
{
  "code": "LINE01",
  "name": "Dây chuyền sản sản xuất bản mạch driver"
}
```

- Response thành công   
> HTTP 201
```
{
  "success": true,
  "code": "CREATED",
  "message": "Created successfully",
  "data": {
    "id": 3,
    "code": "LINE01",
    "name": "Dây chuyền sản sản xuất bản mạch driver",
    "areaId": 1,
    "status": 0,
    "createdAt": "2026-12-15T10:30:00Z",
    "updatedAt": null,
    "rowVersion": "AAAAAAAAB9E="
  },
  "errors": null,
  "timestamp": "2026-12-15T10:30:00Z"
}
```

- Response - Mã dây chuyền đã tồn tại
> HTTP 409
```
{
  "success": false,
  "code": "LINE_CODE_EXISTS",
  "message" : "Line code already exists",
  "data": null,
  "errors": [
    "Line code already exists"
  ],
  "timestamp": "2026-12-15T10:30:00Z"
}
```

- Response - Xưởng không tồn tại
> HTTP 404
```
{
  "success": false,
  "code": "AREA_NOT_FOUND",
  "message" : "Area not found",
  "data": null,
  "errors": [
    "Area not found"
  ],
  "timestamp": "2026-12-15T10:30:00Z"
}
```

### 3.2. Sửa dây chuyền
- Request
```
</> HTTP
PATCH /api/lines/3
Content-Type: application/json
```
```
</> JSON
{
  "name": "Dây chuyền sản sản xuất bản mạch LED",
  "rowVersion": "AAAAAAAAB9E="
}
```
- Response thành công   
> HTTP 200
```
{
  "success": true,
  "code": "UPDATED",
  "message": "Updated successfully",
  "data": {
    "id": 3,
    "code": "LINE01",
    "name": "Dây chuyền sản sản xuất bản mạch LED",
    "areaId": 1,
    "status": 0,
    "createdAt": "2026-12-15T10:30:00Z",
    "updatedAt": "2026-12-16T10:30:00Z",
    "rowVersion": "AAAAAAAAB9I="
  },
  "errors": null,
  "timestamp": "2026-12-16T10:30:00Z"
}
```

- Response - Dây chuyền không tồn tại
> HTTP 404
```
{
  "success": false,
  "code": "LINE_NOT_FOUND",
  "message" : "Line not found",
  "data": null,
  "errors": [
    "Line not found"
  ],
  "timestamp": "2026-12-15T10:30:00Z"
}
```

- Response - Thất bại do dữ liệu đã được người khác chỉnh sửa
> HTTP 412
```
{
  "success": false,
  "code": "LINE_PRECONDITION_FAILED",
  "message": "Line has been modified by another user",
  "data": null,
  "errors": [
    "Line has been modified by another user"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

### 3.3. Xóa nhà dây chuyền
- Request
```
</> HTTP
DELETE /api/lines/3
Content-Type: application/json
```
- Response - Thành công
> HTTP 200
```
{
  "success": true,
  "code": "DELETED",
  "message": "Deleted successfully",
  "data": {
    "id": 3
  },
  "errors": null,
  "timestamp": "2026-12-17T10:30:00Z"
}
```

- Response - Không thành công do có con đang hoạt động
> HTTP 409
```
{
  "success": false,
  "code": "LINE_HAS_DEPENDENCIES",
  "message": "Active child data exists",
  "data": null,
  "errors": [
    "Active child data exists"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

### 3.4. Xem danh sách dây chuyền
- Request
```
</> HTTP
GET /api/lines?areaId=1&pageIndex=1&pageSize=10&keyword=LINE
```
- Response - Thành công
> HTTP 200
```
{
  "success": true,
  "code": "SUCCESS",
  "message": "Data retrieved successfully",
  "data": {
    "items": [
      {
        "id": 1,
        "code": "LINE01",
        "name": "Dây chuyền hàn mạch",
        "areaId": 1,
        "status": 0,
        "createdAt": "2026-12-15T10:30:00Z",
        "updatedAt": null,
        "rowVersion": "AAAAAAAAB9E="
      },
      {
        "id": 2,
        "code": "LINE02",
        "name": "Dây chuyền lắp ráp đèn led buld",
        "areaId": 1,
        "status": 1,
        "createdAt": "2026-12-15T10:30:00Z",
        "updatedAt": "2026-12-16T10:30:00Z",
        "rowVersion": "AAAAAAAAB9F="
      }
    ],
    "pagination": {
      "pageIndex": 1,
      "pageSize": 10,
      "totalItems": 2,
      "totalPages": 1
    }
  },
  "errors": null,
  "timestamp": "2026-12-15T10:30:00Z"
}
```

- Response - Không có dữ liệu
> HTTP 200
```
{
  "success": true,
  "code": "SUCCESS",
  "message": "Data retrieved successfully",
  "data": {
    "items": [],
    "pagination": {
      "page": 1,
      "pageSize": 10,
      "totalItems": 0,
      "totalPages": 0
    }
  },
  "errors": null,
  "timestamp": "2026-12-15T10:30:00Z"
}
```

### 3.5. Xem chi tiết thông tin dây chuyền
- Request
```
</> HTTP
GET /api/lines/1
```

- Response - Thành công
> HTTP 200
```
{
  "success": true,
  "code": "SUCCESS",
  "message": "Data retrieved successfully",
  "data": {
    "id": 1,
    "code": "LINE01",
    "name": "Dây chuyền hàn mạch",
    "areaId": 1,
    "status": 0,
    "createdAt": "2026-12-15T10:30:00Z",
    "updatedAt": null,
    "rowVersion": "AAAAAAAAB9E=",
    "workstations": [],
    "workflow": {},
    "workflowDetails": []
  },
  "errors": null,
  "timestamp": "2026-12-15T10:30:00Z"
}
```

### 3.6. Chuyển trạng thái dây chuyền sang hoạt động
- Request
```
</> HTTP
PATCH /api/lines/1/active
Content-Type: application/json
```
```
</> JSON
{
  "rowVersion": "AAAAAAAAB9E="
}
```

- Response - Thành công
> HTTP 200
```
{
  "success": true,
  "code": "UPDATED",
  "message": "Operation completed successfully",
  "data": {
    "id": 1,
    "code": "LINE01",
    "name": "Dây chuyền sản sản xuất bản mạch LED",
    "areaId": 1,
    "status": 1,
    "createdAt": "2026-12-15T10:30:00Z",
    "updatedAt": "2026-12-16T10:30:00Z",
    "rowVersion": "AAAAAAAAB9I="
  },
  "errors": null,
  "timestamp": "2026-12-16T10:30:00Z"
}
```

- Response - Thất bại do chưa cấu hình quy trình làm việc
> HTTP 409
```
{
  "success": false,
  "code": "LINES_HAS_NO_WORKFLOWS",
  "message": "Cannot activate a line that has no workflow",
  "data": null,
  "errors": [
    "Cannot activate a line that has no workflow"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

- Response - Thất bại do dữ liệu đã được người khác chỉnh sửa
> HTTP 412
```
{
  "success": false,
  "code": "LINE_PRECONDITION_FAILED",
  "message": "Line has been modified by another user",
  "data": null,
  "errors": [
    "Line has been modified by another user"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

### 3.7. Chuyển trạng thái dây chuyền sang bảo trì
- Request
```
</> HTTP
PATCH /api/lines/1/maintenance
Content-Type: application/json
```
```
</> JSON
{
  "rowVersion": "AAAAAAAAB9E="
}
```

- Response - Thành công
> HTTP 200
```
{
  "success": true,
  "code": "UPDATED",
  "message": "Operation completed successfully",
  "data": {
    "id": 1,
    "code": "LINE01",
    "name": "Dây chuyền sản sản xuất bản mạch LED",
    "areaId": 1,
    "status": 2,
    "createdAt": "2026-12-15T10:30:00Z",
    "updatedAt": "2026-12-16T10:30:00Z",
    "rowVersion": "AAAAAAAAB9I="
  },
  "errors": null,
  "timestamp": "2026-12-16T10:30:00Z"
}
```

- Response - Thất bại do quy trình làm việc hiện đang ở trạng thái không thể chuyển sang bảo trì
> HTTP 409
```
{
  "success": false,
  "code": "LINES_INVALID_STATUS",
  "message": "Invalid line status transition",
  "data": null,
  "errors": [
    "Invalid line status transition"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

- Response - Thất bại do dữ liệu đã được người khác chỉnh sửa
> HTTP 412
```
{
  "success": false,
  "code": "LINE_PRECONDITION_FAILED",
  "message": "Line has been modified by another user",
  "data": null,
  "errors": [
    "Line has been modified by another user"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

### 3.8. Chuyển trạng thái dây chuyền sang khoá
- Request
```
</> HTTP
PATCH /api/lines/1/disabled
Content-Type: application/json
```
```
</> JSON
{
  "rowVersion": "AAAAAAAAB9E="
}
```
- Response - Thành công
> HTTP 200
```
{
  "success": true,
  "code": "UPDATED",
  "message": "Operation completed successfully",
  "data": {
    "id": 1,
    "code": "LINE01",
    "name": "Dây chuyền sản sản xuất bản mạch LED",
    "areaId": 1,
    "status": 3,
    "createdAt": "2026-12-15T10:30:00Z",
    "updatedAt": "2026-12-16T10:30:00Z",
    "rowVersion": "AAAAAAAAB9I="
  },
  "errors": null,
  "timestamp": "2026-12-16T10:30:00Z"
}
```

- Response - Thất bại do quy trình làm việc hiện đang ở trạng thái không thể chuyển sang trạng thái khóa
> HTTP 409
```
{
  "success": false,
  "code": "LINES_INVALID_STATUS",
  "message": "Invalid line status transition",
  "data": null,
  "errors": [
    "Invalid line status transition"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```

- Response - Thất bại do dữ liệu đã được người khác chỉnh sửa
> HTTP 412
```
{
  "success": false,
  "code": "LINE_PRECONDITION_FAILED",
  "message": "Line has been modified by another user",
  "data": null,
  "errors": [
    "Line has been modified by another user"
  ],
  "timestamp": "2026-12-17T10:30:00Z"
}
```
