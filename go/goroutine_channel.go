ch := make(chan string)
go func() { ch <- "Done from goroutine!" }()
fmt.Println(<-ch)