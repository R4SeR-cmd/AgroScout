#!/bin/sh
set -e
# Том Docker монтується root:root — процес «app» не може писати без chown на старті.
mkdir -p /app/uploads
chown -R app:app /app/uploads
chmod -R u+rwX /app/uploads
if command -v runuser >/dev/null 2>&1; then
  exec runuser -u app -- dotnet /app/Post.API.dll
fi
exec su -s /bin/sh app -c "cd /app && exec dotnet Post.API.dll"
