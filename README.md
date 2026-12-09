# Tower of Star — Turn-Based Card Battle Game

Dự án lấy cảm hứng từ Slay the Spire và thể loại Roguelike Deck-building. Một số tài nguyên hình ảnh của bên thứ ba được sử dụng làm placeholder trong prototype, không phải đồ họa gốc của dự án. Quyền đối với các tài nguyên thuộc về chủ sở hữu tương ứng.

Tower of Star là dự án game chiến thuật thẻ bài 2D theo lượt được phát triển bằng Unity và C#, lấy cảm hứng từ Slay the Spire và thể loại Roguelike Deck-building. Dự án tập trung vào cơ chế sử dụng thẻ bài, quản lý năng lượng và xây dựng hệ thống chiến đấu có khả năng mở rộng.

## Story Concept

Trong một thế giới từng được soi sáng bởi sức mạnh của các vì sao, một tòa tháp bí ẩn xuất hiện sau sự kiện những vì sao lần lượt biến mất khỏi bầu trời. Bên trong tòa tháp tồn tại những sinh vật bị tha hóa, các nền văn minh đã lụi tàn và những bí mật về nguồn gốc của sức mạnh cổ đại.

Người chơi vào vai The Wanderer, một lữ khách không còn ký ức về quá khứ, bắt đầu hành trình chinh phục tòa tháp để tìm kiếm sự thật. Mỗi tầng tháp là một thử thách, nơi người chơi phải chiến đấu, thu thập thẻ bài và khám phá những mảnh ký ức đã mất.

Càng tiến sâu vào tòa tháp, người chơi càng nhận ra rằng sự biến mất của các vì sao có thể liên quan trực tiếp đến chính mình. Liệu mục đích cuối cùng của hành trình là khôi phục ánh sáng cho thế giới, hay chấm dứt một vòng lặp đã tồn tại từ rất lâu?


## Ý tưởng dự án

Người chơi sử dụng các thẻ bài tấn công và phòng thủ để chiến đấu với đối thủ. Khi bắt đầu mỗi lượt, người chơi được hồi năng lượng và rút bài. Mỗi thẻ có mức tiêu hao năng lượng riêng, vì vậy người chơi cần cân nhắc giữa việc gây sát thương và tích lũy điểm phòng thủ (Block) để chống lại đòn tấn công tiếp theo.

Dự án phân tách dữ liệu thẻ bài, thẻ bài trong trận, quản lý bộ bài, logic nhân vật, trạng thái chiến đấu và giao diện thành các thành phần riêng biệt, tạo nền tảng để mở rộng gameplay.

## Tính năng chính

- **Turn-Based Combat:** Chiến đấu luân phiên giữa người chơi và đối thủ, xử lý chiến thắng và thất bại.
- **Card System:** Cấu hình thẻ tấn công và phòng thủ bằng ScriptableObject, tách dữ liệu gốc khỏi thẻ bài trong trận.
- **Deck Management:** Quản lý chồng bài rút, bài trên tay, chồng bài bỏ và tự động xáo lại bài khi cần.
- **Energy System:** Kiểm tra năng lượng tiêu hao khi sử dụng thẻ và hồi năng lượng đầu lượt.
- **Character System:** Quản lý máu, điểm phòng thủ, hấp thụ sát thương và điều kiện thất bại.
- **Enemy Intent:** Hiển thị trước đòn tấn công của đối thủ.
- **Battle UI:** Cập nhật thanh máu, năng lượng, khả năng sử dụng thẻ, số lượng bài và kết quả trận đấu.
- **Editor Tools:** Tự động tạo dữ liệu thẻ bài, prefab và scene Battle Prototype bằng Unity Editor scripting.

## Gameplay Flow

<img width="1302" height="1924" alt="mermaid-diagram (7)" src="https://github.com/user-attachments/assets/3c81f753-eb7b-4c94-9b85-7038c1d9cecd" />

## Công nghệ sử dụng

| Thành phần | Công nghệ |
| --- | --- |
| Game Engine | Unity 6 (6000.0.71f1) |
| Ngôn ngữ lập trình | C# |
| Rendering | Universal Render Pipeline (URP), 2D |
| Giao diện | Unity UI (uGUI), TextMesh Pro |
| Quản lý dữ liệu | ScriptableObject |
| Kiến trúc | Component-based, Data-driven |
| Lập trình | OOP, C# Events, Unity Coroutines |
| Công cụ phát triển | Unity Editor Scripting, Unity MCP |



| Quản lý mã nguồn | Git, GitHub |

