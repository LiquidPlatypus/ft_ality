NAME    = ft_ality
PROJECT = ft_ality.fsproj
OUT     = build

all: $(NAME)

$(NAME):
	dotnet publish $(PROJECT) -c Release -o $(OUT)
	printf '#!/bin/sh\nexec dotnet "$$(dirname "$$0")/$(OUT)/ft_ality.dll" "$$@"\n' > $(NAME)
	chmod +x $(NAME)

clean:
	rm -rf $(OUT) bin obj

fclean: clean
	rm -f $(NAME)

re: fclean all

.PHONY: all clean fclean re