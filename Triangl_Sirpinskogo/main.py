import matplotlib.pyplot as plt


def sierpinski_triangle(ax, vertices, depth):
    if depth == 0:
        # Рисуем треугольник
        triangle = plt.Polygon(vertices, fill=True, edgecolor='black')
        ax.add_patch(triangle)
    else:
        # Находим середины сторон
        mid01 = [(vertices[0][0] + vertices[1][0]) / 2, (vertices[0][1] + vertices[1][1]) / 2]
        mid12 = [(vertices[1][0] + vertices[2][0]) / 2, (vertices[1][1] + vertices[2][1]) / 2]
        mid20 = [(vertices[2][0] + vertices[0][0]) / 2, (vertices[2][1] + vertices[0][1]) / 2]

        # Рекурсивно рисуем три меньших треугольника
        sierpinski_triangle(ax, [vertices[0], mid01, mid20], depth - 1)
        sierpinski_triangle(ax, [vertices[1], mid12, mid01], depth - 1)
        sierpinski_triangle(ax, [vertices[2], mid20, mid12], depth - 1)


# Основная часть программы
fig, ax = plt.subplots()
ax.set_aspect('equal')
ax.axis('off')

# Начальные вершины большого треугольника
vertices = [[0, 0], [1, 0], [0.5, 0.866]]  # равносторонний треугольник

# Уровень рекурсии
depth = int(input("Введите рекурсию: "))

sierpinski_triangle(ax, vertices, depth)

plt.show()