#!/bin/bash
# FactoryWorld - Dosya değişikliği izleyici + otomatik push
PROJECT="/home/ubuntu/FactoryWorld_Unity"
DEBOUNCE=10

echo "🔍 FactoryWorld izleniyor... Değişiklikler otomatik push edilecek."

while true; do
    inotifywait -r -e modify,create,delete,move \
        --exclude '(\.git|Library|Temp|obj|\.tmp)' \
        "$PROJECT/Assets" "$PROJECT/ProjectSettings" "$PROJECT/Packages" \
        -q --format '%f' 2>/dev/null
    
    echo "📝 Değişiklik algılandı, $DEBOUNCE saniye bekleniyor..."
    sleep $DEBOUNCE
    bash "$PROJECT/autopush.sh"
done
