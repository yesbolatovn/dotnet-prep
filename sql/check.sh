#!/bin/sh
# ./check.sh        check all answers
# ./check.sh 09     check question 09 and show both results
cd "$(dirname "$0")" || exit 1
db=$(mktemp)
trap 'rm -f "$db"' EXIT
sqlite3 "$db" < setup.sql || exit 1

pass=0 fail=0 todo=0
for answer in answers/${1:-*}.sql; do
  n=$(basename "$answer" .sql)
  if ! grep -qvE '^[[:space:]]*(--.*)?$' "$answer"; then
    todo=$((todo + 1)); [ -n "$1" ] && { head -1 "$answer"; echo "TODO"; }; continue
  fi
  expected=$(sqlite3 "$db" < "solutions/$n.sql" 2>&1)
  actual=$(sqlite3 -readonly "$db" < "$answer" 2>&1)
  if [ "$expected" = "$actual" ]; then pass=$((pass + 1)); echo "PASS Q$n"
  else fail=$((fail + 1)); echo "FAIL Q$n"; fi
  if [ -n "$1" ]; then
    head -1 "$answer"
    printf '\n--- expected ---\n%s\n--- yours ---\n%s\n' "$expected" "$actual"
  fi
done
echo "Passed $pass, failed $fail, not started $todo"
