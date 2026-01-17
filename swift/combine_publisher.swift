let publisher = [1, 2, 3].publisher
    .map { $0 * 2 }
    .sink { print($0) }