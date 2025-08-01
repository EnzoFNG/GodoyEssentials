namespace GodoyEssentials.Base.Messages;

public static class ValueObjectMessages
{
    #region URL
    public const string URL_IS_INVALID_MESSAGE = "A URL é inválida.";
    #endregion

    #region Documento
    public const string CPF_OR_CNPJ_IS_INVALID_MESSAGE = "O document (CPF ou CNPJ) é inválido.";
    #endregion

    #region Telefone
    public const string PHONE_NUMBER_IS_INVALID_MESSAGE = "O número de telefone é inválido.";
    #endregion

    #region Email
    public const string EMAIL_IS_INVALID_MESSAGE = "O e-mail é inválido.";
    #endregion

    #region Endereço
    public const string ZIP_CODE_IS_INVALID = "O CEP é inválido.";

    public const string STREET_CANNOT_BE_EMPTY_MESSAGE = "A rua não pode estar vazia.";
    public const string STREET_MINIMUM_LENGTH_MESSAGE = "A rua deve conter mais de 3 caracteres.";
    public const string STREET_MAXIMUM_LENGTH_MESSAGE = "A rua deve conter menos de 50 caracteres.";

    public const string ADDRESS_NUMBER_CANNOT_BE_EMPTY_MESSAGE = "O número não pode estar vazio.";
    public const string ADDRESS_NUMBER_IS_INVALID_MESSAGE = "O número é inválido.";
    public const string ADDRESS_NUMBER_MAXIMUM_LENGTH_MESSAGE = "O número deve conter menos de 10 caracteres.";

    public const string NEIGHBORHOOD_CANNOT_BE_EMPTY_MESSAGE = "O bairro não pode estar vazio.";
    public const string NEIGHBORHOOD_MINIMUM_LENGTH_MESSAGE = "O bairro deve conter mais de 3 caracteres.";
    public const string NEIGHBORHOOD_MAXIMUM_LENGTH_MESSAGE = "O bairro deve conter menos de 50 caracteres.";

    public const string CITY_CANNOT_BE_EMPTY_MESSAGE = "A cidade não pode estar vazia.";
    public const string CITY_MINIMUM_LENGTH_MESSAGE = "A cidade deve conter mais de 3 caracteres.";
    public const string CITY_MAXIMUM_LENGTH_MESSAGE = "A cidade deve conter menos de 50 caracteres.";

    public const string COMPLEMENT_CANNOT_BE_EMPTY_MESSAGE = "O complemento não pode estar vazio.";
    public const string COMPLEMENT_MINIMUM_LENGTH_MESSAGE = "O complemento deve conter mais de 3 caracteres.";
    public const string COMPLEMENT_MAXIMUM_LENGTH_MESSAGE = "O complemento deve conter menos de 50 caracteres.";
    #endregion

    #region Dinheiro
    public const string MONEY_CANNOT_BE_NEGATIVE_MESSAGE = "O valor monetário não pode ser negativo.";
    #endregion

    #region Código do Ingresso
    public const string ORDER_TICKET_CODE_IS_EMPTY_MESSAGE = "O código único do ingresso não pode ser vazio.";
    public const string ORDER_TICKET_CODE_IS_INVALID_MESSAGE = "O código único do ingresso é inválido.";
    #endregion

    #region Código da Transação (Pagamento)
    public const string TRANSACTION_REFERENCE_CODE_IS_EMPTY_MESSAGE = "O código de referência da transação não pode ser vazio.";
    public const string TRANSACTION_REFERENCE_CODE_IS_INVALID_MESSAGE = "O código de referência da transação é inválido.";
    #endregion

    #region Meus Ingressos
    public const string TICKET_BOUGHT_CANT_BE_FINISHED_MESSAGE = "O ingresso comprado não pode ser finalizado pois o evento ainda não ocorreu.";
    #endregion

    #region Coordenadas (Ponto Geográfico)
    public const string LATITUDE_IS_OUT_OF_RANGE_MESSAGE = "A latitude é inválida. O valor precisa estar entre -90 e 90";
    public const string LONGITUDE_IS_OUT_OF_RANGE_MESSAGE = "A longitude é inválida. O valor precisa estar entre -180 e 180";
    #endregion

    #region Estado
    public const string STATE_IS_INVALID_MESSAGE = "O estado é inválido.";
    #endregion
}