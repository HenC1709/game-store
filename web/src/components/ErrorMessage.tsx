import './ErrorMessage.css'
export default function ErrorMessage({ message }: { message: string }) {
    return (
        <div className="Error-Message" role="alert">
            <p className="Error-Message__text">{message}</p>
        </div>
    )
}