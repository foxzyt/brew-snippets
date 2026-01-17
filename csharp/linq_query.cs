var results = list.Where(x => x.IsActive)
                  .OrderBy(x => x.Name)
                  .Select(x => new { x.Id, x.Name });