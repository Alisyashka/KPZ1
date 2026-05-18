В проєкті за основу була взята парадигма програмування ООП

ООП базується на 4 основних принципах програмування, але лише 3 були використані в коді

Принцип наслідування
Цей принцип описано в абстрактному класі [Tools.cs](PaintClasses/Tools.cs) Суть наслідування полягає в тому, що базовий клас задає спільний інтерфейс для всіх інструментів малювання, а дочірні класи наслідують ці методи та реалізують їх по-своєму.
У даному проєкті є декілька дочірніх класів: [BrushTool](PaintClasses/BrushTool.cs), [EraserTool](PaintClasses/EraserTool.cs), [EyedropperTool](PaintClasses/EyedropperTool.cs). Всі вони наслідують [Tools.cs](PaintClasses/Tools.cs) та перевизначають методи [OnMouseDown](PaintClasses/Tools.cs#L7), [OnMouseMove](PaintClasses/Tools.cs#L8), [OnMouseUp](PaintClasses/Tools.cs#L9) відповідно до своєї логіки роботи.

Принцип інкапсуляції
Суть цього принципу полягає в обмеженні доступу до внутрішніх даних об'єкта, щоб уникнути їх неправильного використання.
Наприклад, у класах [BrushTool](PaintClasses/BrushTool.cs) та [EraserTool](PaintClasses/EraserTool.cs) використовується приховування полів [private](PaintClasses/EraserTool.cs#L12), таких як [canvas](PaintClasses/EraserTool.cs#L12), [brush](PaintClasses/BrushTool.cs#L13), [thickness][brush](PaintClasses/BrushTool.cs#L14), [eraserRadius](PaintClasses/EraserTool.cs#L13). Це дозволяє керувати доступом до цих даних лише через методи класу, що забезпечує контрольовану поведінку інструментів.

Принцип поліморфізму
Суть цього принципу полягає в тому, що один і той самий інтерфейс може мати різну реалізацію.
У даному проєкті це реалізовано через абстрактні методи класу [Tools.cs](PaintClasses/Tools.cs): [OnMouseDown](PaintClasses/Tools.cs#L7), [OnMouseMove](PaintClasses/Tools.cs#L8), [OnMouseUp](PaintClasses/Tools.cs#L9)
Кожен інструмент ([BrushTool](PaintClasses/BrushTool.cs), [EraserTool](PaintClasses/EraserTool.cs), [EyedropperTool](PaintClasses/EyedropperTool.cs)) реалізує ці методи по-різному:

[BrushTool](PaintClasses/BrushTool.cs) малює лінії на Canvas
[EraserTool](PaintClasses/EraserTool.cs) видаляє елементи в радіусі курсора
[EyedropperTool](PaintClasses/EyedropperTool.cs) визначає колір пікселя на екрані

Таким чином, під час виконання програми викликається саме та реалізація методу, яка відповідає активному інструменту, навіть якщо звернення відбувається через базовий тип [Tools.cs](PaintClasses/Tools.cs).

Принцип абстракції
Був частково використаний у вигляді абстрактного класу [Tools.cs](PaintClasses/Tools.cs), який визначає лише загальну поведінку інструментів без конкретної реалізації.
Проте повноцінне використання абстракції (наприклад, через інтерфейси або складніші абстрактні моделі) у проєкті відсутнє.