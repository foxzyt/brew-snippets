viewModelScope.launch {
    val data = repository.getData()
    _uiState.value = data
}