# Инструкция по установке зависимостей

## Проблема с политикой выполнения PowerShell

Если вы получаете ошибку о политике выполнения при запуске `npm install`, выполните одну из следующих команд:

### Вариант 1: Изменить политику для текущего сеанса (рекомендуется)

В PowerShell выполните:

```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope Process
```

Затем запустите:

```powershell
npm install
```

### Вариант 2: Использовать обычный CMD

Откройте обычную командную строку (cmd.exe) вместо PowerShell и выполните:

```cmd
cd hotelbookingsystem.ui
npm install
```

### Вариант 3: Изменить политику глобально (требует прав администратора)

В PowerShell от имени администратора выполните:

```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

## После установки зависимостей

Запустите проект:

```bash
npm run dev
```

