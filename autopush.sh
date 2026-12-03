#!/bin/bash
# FactoryWorld - Otomatik GitHub Push Scripti

cd /home/ubuntu/FactoryWorld_Unity

# PAT'i secrets dosyasından oku
PAT=$(python3 -c "import json; d=json.load(open('/home/ubuntu/.config/abacusai_auth_secrets.json')); print(d['GITHUB PAT']['secrets']['github_pat']['value'])" 2>/dev/null)

if [ -z "$PAT" ]; then
    echo "❌ GitHub PAT bulunamadı!"
    exit 1
fi

CHANGED=$(git status --porcelain)
if [ -n "$CHANGED" ]; then
    TIMESTAMP=$(date "+%Y-%m-%d %H:%M")
    git add -A
    git commit -m "Otomatik güncelleme: $TIMESTAMP"
    git remote set-url origin "https://kadirbugra2:${PAT}@github.com/kadirbugra2/FactoryWorld-Unity.git"
    git push origin master 2>&1
    git remote set-url origin "https://github.com/kadirbugra2/FactoryWorld-Unity.git"
    echo "✅ GitHub'a push edildi: $TIMESTAMP"
else
    echo "ℹ️  Değişiklik yok, push atlandı."
fi
