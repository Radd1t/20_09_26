Это ваш консольный проект "20_09_26" в том виде, в котором он был
после разбора с интерфейсом IPrimary (до начала задания про Core/Dal/Bll).

Файлы:
  20_09_26.csproj, 20_09_26.sln, App.config  - исходные служебные файлы проекта
  IPrimary.cs, IRepository.cs                - контракты
  FileRepository.cs                          - общая логика работы с файлом
  Shop.cs, Good.cs, Client.cs                - модели (реализуют IPrimary)
  ShopFileRepository.cs,
  GoodFileRepository.cs,
  ClientFileRepository.cs                    - репозитории для .txt файлов
  Program.cs                                 - демонстрация Create/Read/Update/Delete

Как восстановить:
1. Откройте в Visual Studio файл 20_09_26.sln (если его там нет -
   можно создать новый Console App (.NET Framework) с именем 20_09_26
   и подключить туда эти .cs файлы).
2. Скопируйте все .cs файлы и App.config в папку проекта рядом с .csproj.
3. В Solution Explorer включите "Показать все файлы", ПКМ по каждому
   новому файлу -> "Включить в проект".
4. Соберите (Ctrl+Shift+B) и запустите (F5).

Дальше поверх этого проекта делается задание 3 (Core/Shop.Dal/Shop.Bll) -
см. архив task3_sources.zip и инструкции в чате.
