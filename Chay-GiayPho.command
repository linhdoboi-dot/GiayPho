#!/bin/zsh
# Open this file with Terminal on macOS. Keep the Terminal window open.
cd -- "$(dirname -- "$0")" || exit 1

giaypho_dotnet="$HOME/Library/Application Support/dotnetup/dotnet/dotnet"
if [[ ! -x "$giaypho_dotnet" ]]; then
    giaypho_dotnet="$(command -v dotnet)"
fi
if [[ -z "$giaypho_dotnet" ]]; then
    echo "Không tìm thấy .NET SDK. Cần cài .NET SDK 10."
    read "?Nhấn Enter để đóng…"
    exit 1
fi

echo "Giày Phố: http://localhost:5000"
echo "Component: http://localhost:5000/components.html"
echo "Giữ cửa sổ Terminal này mở. Nhấn Ctrl+C để dừng website."
"$giaypho_dotnet" run --project GiayPho.csproj --launch-profile http
giaypho_exit=$?
if [[ "$giaypho_exit" -ne 0 ]]; then
    echo "Ứng dụng dừng với lỗi ở trên."
    read "?Nhấn Enter để đóng…"
fi
exit "$giaypho_exit"
